using DiGi.Harness.Classes;

namespace DiGi.Harness
{
    public static partial class Query
    {
        /// <summary>
        /// Counts the characters a streamed response holds so far: text, thinking, tool names and inputs, signatures and redacted data of all its blocks.
        /// </summary>
        /// <param name="completionState">The response state.</param>
        /// <returns>The number of characters; zero when <paramref name="completionState"/> is null.</returns>
        public static long Characters(this CompletionState? completionState)
        {
            long result = 0;
            if (completionState is null)
            {
                return result;
            }

            foreach (ContentState contentState in completionState.ContentStates.Values)
            {
                result += contentState.StringBuilder.Length + (contentState.Name?.Length ?? 0) + (contentState.Signature?.Length ?? 0) + (contentState.RedactedData?.Length ?? 0);
            }

            return result;
        }
    }
}
