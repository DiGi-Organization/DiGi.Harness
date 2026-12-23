using DiGi.Harness.Classes;
using System;
using System.Text.Json.Nodes;

namespace DiGi.Harness
{
    public static partial class Query
    {
        /// <summary>
        /// Estimates the tokens of a model request whose answer did not come to its end, since the provider bills them all the same.
        /// <para>Counts the provider has already reported are used. The rest is estimated from the length of the request and of the answer so far, at <see cref="Constants.Default.CharactersPerToken"/> characters a token.</para>
        /// </summary>
        /// <param name="completionState">The answer so far, or null when none had begun.</param>
        /// <param name="body">The request body.</param>
        /// <returns>The reported or estimated usage.</returns>
        public static Usage EstimatedUsage(this CompletionState? completionState, JsonObject? body)
        {
            int inputTokens = completionState?.InputTokens ?? 0;
            int cacheReadInputTokens = completionState?.CacheReadInputTokens ?? 0;
            int cacheCreationInputTokens = completionState?.CacheCreationInputTokens ?? 0;
            if (inputTokens == 0 && cacheReadInputTokens == 0 && cacheCreationInputTokens == 0)
            {
                inputTokens = Tokens(body?.ToJsonString().Length ?? 0);
            }

            // Anthropic reports a first count of output tokens at the start of the answer and the real one only at its end.
            int outputTokens = Math.Max(completionState?.OutputTokens ?? 0, Tokens(completionState.Characters()));

            return new Usage(inputTokens, outputTokens, cacheReadInputTokens, cacheCreationInputTokens);

            static int Tokens(long characters)
            {
                return (int)Math.Min((characters + Constants.Default.CharactersPerToken - 1) / Constants.Default.CharactersPerToken, int.MaxValue);
            }
        }
    }
}
