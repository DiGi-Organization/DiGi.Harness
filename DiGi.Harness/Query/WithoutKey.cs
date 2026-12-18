using System;
using System.Text.RegularExpressions;

namespace DiGi.Harness
{
    public static partial class Query
    {
        /// <summary>
        /// Returns a text of a model provider with the API key, and anything that looks like one, replaced by <see cref="Constants.ApiKey.Replacement"/>.
        /// <para>Some providers repeat the key in an error, whole, masked or cut. Removed are: the key itself; any word that shares <see cref="Constants.ApiKey.FragmentCharacters"/> or more consecutive characters with it; a word shortened with dots that keeps its start or its end; a word masked with asterisks or bullets; and a word starting with one of <see cref="Constants.ApiKey.Prefixes"/>. Apply it before cutting the text, so that no part of a key is left at the end.</para>
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="key">The key used for the request, or null when there was none.</param>
        /// <returns>The text without keys, or null when <paramref name="text"/> is null.</returns>
        public static string? WithoutKey(this string? text, string? key)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            string result = string.IsNullOrWhiteSpace(key) ? text : text.Replace(key, Constants.ApiKey.Replacement, StringComparison.Ordinal);

            return Regex.Replace(result, @"[A-Za-z0-9_\-*•.…]{4,}", match =>
            {
                string word = match.Value.TrimEnd('.', '…');
                return IsKey(word) ? string.Concat(Constants.ApiKey.Replacement, match.Value[word.Length..]) : match.Value;
            }, RegexOptions.CultureInvariant);

            bool IsKey(string word)
            {
                if (word.Contains("***", StringComparison.Ordinal) || word.Contains("•••", StringComparison.Ordinal))
                {
                    return true;
                }

                foreach (string prefix in Constants.ApiKey.Prefixes)
                {
                    if (word.Length >= Constants.ApiKey.FragmentCharacters && word.StartsWith(prefix, StringComparison.Ordinal))
                    {
                        return true;
                    }
                }

                if (string.IsNullOrWhiteSpace(key))
                {
                    return false;
                }

                for (int i = 0; i + Constants.ApiKey.FragmentCharacters <= word.Length; i++)
                {
                    if (key.AsSpan().IndexOf(word.AsSpan(i, Constants.ApiKey.FragmentCharacters), StringComparison.Ordinal) >= 0)
                    {
                        return true;
                    }
                }

                string[] parts = word.Split(["...", "…"], StringSplitOptions.None);
                return parts.Length > 1 && ((parts[0].Length > 2 && key.StartsWith(parts[0], StringComparison.Ordinal)) || (parts[^1].Length > 2 && key.EndsWith(parts[^1], StringComparison.Ordinal)));
            }
        }
    }
}
