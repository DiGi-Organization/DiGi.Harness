using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DiGi.Harness
{
    public static partial class Query
    {
        /// <summary>
        /// Reads how long a model provider asks to wait from the body of its error. Google names the time there (<c>"retryDelay": "20s"</c>) and sends no <c>Retry-After</c> header.
        /// </summary>
        /// <param name="error">The error body.</param>
        /// <returns>The seconds, rounded up, or null when the body names no time.</returns>
        public static int? RetryAfterSeconds(this string? error)
        {
            if (error is null)
            {
                return null;
            }

            Match match = Regex.Match(error, "\"retryDelay\"\\s*:\\s*\"([0-9]{1,8}(?:\\.[0-9]{1,9})?)s\"", RegexOptions.CultureInvariant);
            if (!match.Success)
            {
                return null;
            }

            int result = (int)Math.Ceiling(double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture));
            return result > 0 ? result : null;
        }
    }
}
