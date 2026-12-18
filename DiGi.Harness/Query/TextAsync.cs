using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the start of an HTTP body as UTF-8 text and leaves the rest unread, so that an endless body cannot fill the memory.
        /// </summary>
        /// <param name="httpContent">The body.</param>
        /// <param name="maxBytes">The maximum number of bytes read.</param>
        /// <param name="cancellationToken">The token that cancels the reading.</param>
        /// <returns>The text; empty when there is no body or <paramref name="maxBytes"/> is zero or less.</returns>
        public static async Task<string> TextAsync(this HttpContent? httpContent, int maxBytes, CancellationToken cancellationToken = default)
        {
            if (httpContent is null || maxBytes <= 0)
            {
                return string.Empty;
            }

            using Stream stream = await httpContent.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            byte[] bytes = new byte[maxBytes];
            int count = await stream.ReadAtLeastAsync(bytes, maxBytes, false, cancellationToken).ConfigureAwait(false);
            return Encoding.UTF8.GetString(bytes, 0, count);
        }
    }
}
