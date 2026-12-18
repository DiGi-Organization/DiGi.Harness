using DiGi.Harness.Classes;
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness
{
    public static partial class Modify
    {
        /// <summary>
        /// Reads a <c>text/event-stream</c> to its end and hands each event to <paramref name="func"/>.
        /// <para>Follows the SSE format: lines are <c>field: value</c> and end with CR, LF or both; <c>data</c> lines of one event are joined with <c>\n</c>; a blank line ends the event; lines starting with <c>:</c> are comments. An event without data is skipped. A last event not followed by a blank line is still delivered.</para>
        /// <para>The limits guard against a stream that never ends: beyond one of them reading stops with an <see cref="InvalidDataException"/>, after the events before it were delivered.</para>
        /// </summary>
        /// <param name="stream">The response stream; it is not disposed.</param>
        /// <param name="func">The handler called for every event, in order.</param>
        /// <param name="maxEventCharacters">The maximum number of characters of one event or one line; zero or less sets no limit.</param>
        /// <param name="maxBytes">The maximum number of bytes of the whole stream, comments included; zero or less sets no limit.</param>
        /// <param name="cancellationToken">The token that stops reading.</param>
        /// <returns>The number of events delivered.</returns>
        public static async Task<int> ReadServerSentEventsAsync(this Stream? stream, Func<ServerSentEvent, CancellationToken, Task>? func, int maxEventCharacters = 0, long maxBytes = 0, CancellationToken cancellationToken = default)
        {
            if (stream is null || func is null)
            {
                return 0;
            }

            int result = 0;
            string? name = null;
            StringBuilder stringBuilder_Line = new();
            StringBuilder stringBuilder_Data = new();
            bool hasData = false;
            bool carriageReturn = false;

            Decoder decoder = Encoding.UTF8.GetDecoder();
            byte[] bytes = new byte[8192];
            char[] chars = new char[Encoding.UTF8.GetMaxCharCount(bytes.Length)];
            long count_Bytes = 0;
            bool first = true;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                int count = await stream.ReadAsync(bytes, cancellationToken).ConfigureAwait(false);
                count_Bytes += count;
                if (maxBytes > 0 && count_Bytes > maxBytes)
                {
                    throw new InvalidDataException("The event stream is longer than the limit.");
                }

                int count_Chars = decoder.GetChars(bytes, 0, count, chars, 0, count == 0);
                int start = 0;
                if (first && count_Chars != 0)
                {
                    first = false;
                    start = chars[0] == '\uFEFF' ? 1 : 0;
                }

                for (int i = start; i < count_Chars; i++)
                {
                    char @char = chars[i];
                    bool lineFeedOfCarriageReturn = carriageReturn && @char == '\n';
                    carriageReturn = @char == '\r';
                    if (lineFeedOfCarriageReturn)
                    {
                        continue;
                    }

                    if (@char is '\r' or '\n')
                    {
                        await ReadLineAsync().ConfigureAwait(false);
                        continue;
                    }

                    stringBuilder_Line.Append(@char);
                    if (maxEventCharacters > 0 && stringBuilder_Line.Length + stringBuilder_Data.Length > maxEventCharacters)
                    {
                        throw new InvalidDataException("An event of the stream is longer than the limit.");
                    }
                }

                if (count == 0)
                {
                    break;
                }
            }

            if (stringBuilder_Line.Length != 0)
            {
                await ReadLineAsync().ConfigureAwait(false);
            }

            await DeliverAsync().ConfigureAwait(false);
            return result;

            async Task ReadLineAsync()
            {
                string line = stringBuilder_Line.ToString();
                stringBuilder_Line.Clear();

                if (line.Length == 0)
                {
                    await DeliverAsync().ConfigureAwait(false);
                    return;
                }

                if (line[0] == ':')
                {
                    return;
                }

                int index = line.IndexOf(':');
                string field = index < 0 ? line : line[..index];
                string value = index < 0 ? string.Empty : line[(index + 1)..];
                if (value.Length != 0 && value[0] == ' ')
                {
                    value = value[1..];
                }

                switch (field)
                {
                    case "event":
                        name = value;
                        break;

                    case "data":
                        if (hasData)
                        {
                            stringBuilder_Data.Append('\n');
                        }

                        stringBuilder_Data.Append(value);
                        hasData = true;
                        break;
                }
            }

            async Task DeliverAsync()
            {
                if (hasData)
                {
                    await func(new ServerSentEvent(name, stringBuilder_Data.ToString()), cancellationToken).ConfigureAwait(false);
                    result++;
                }

                name = null;
                stringBuilder_Data.Clear();
                hasData = false;
            }
        }
    }
}
