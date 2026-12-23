using System;

namespace DiGi.Harness
{
    public static partial class Query
    {
        /// <summary>
        /// Tells a refused key, a used-up limit and a request to wait apart from the other errors of a model provider.
        /// <para>The status alone is not enough: Anthropic answers 400 when a spending limit set by the account owner is reached, Google answers 400 for an invalid key, and 403 also means a region or a content rule. The error's text is therefore searched for the providers' own codes and phrases. A status of 500 or more is always <see cref="Enums.ErrorCategory.UpstreamFault"/>.</para>
        /// </summary>
        /// <param name="error">The error body or the error object of a stream, as text.</param>
        /// <param name="statusCode">The HTTP status, or zero when the error arrived inside a stream.</param>
        /// <returns><see cref="Enums.ErrorCategory.KeyRefused"/>, <see cref="Enums.ErrorCategory.LimitReached"/>, <see cref="Enums.ErrorCategory.TooManyRequests"/>, <see cref="Enums.ErrorCategory.ModelNotFound"/> or <see cref="Enums.ErrorCategory.UpstreamFault"/>.</returns>
        public static Enums.ErrorCategory ErrorCategory(this string? error, int statusCode)
        {
            switch (statusCode)
            {
                case 401:
                    return Enums.ErrorCategory.KeyRefused;

                case 402:
                    return Enums.ErrorCategory.LimitReached;

                // A 404 about a model that is missing; a model that is only not loaded, or a wrong address, stays a fault.
                case 404 when Contains("model") && Contains("not found", "not_found", "does not exist"):
                    return Enums.ErrorCategory.ModelNotFound;

                case >= 500:
                    return Enums.ErrorCategory.UpstreamFault;
            }

            if (Contains("insufficient_quota", "exceeded your current quota", "insufficient balance", "insufficient credits", "credit balance", "billing_error", "usage limits", "key limit exceeded"))
            {
                return Enums.ErrorCategory.LimitReached;
            }

            // After the texts above: OpenAI answers 429 for a used-up credit as well.
            if (statusCode == 429 || Contains("rate_limit_error", "rate_limit_exceeded"))
            {
                return Enums.ErrorCategory.TooManyRequests;
            }

            if (Contains("authentication_error", "permission_error", "invalid_api_key", "API_KEY_INVALID", "API key not valid", "invalid API key", "incorrect API key"))
            {
                return Enums.ErrorCategory.KeyRefused;
            }

            if (Contains("model_not_found", "model not found", "model not exist", "invalid_model", "not a valid model"))
            {
                return Enums.ErrorCategory.ModelNotFound;
            }

            return Enums.ErrorCategory.UpstreamFault;

            bool Contains(params string[] values)
            {
                return error is not null && Array.Exists(values, x => error.Contains(x, StringComparison.OrdinalIgnoreCase));
            }
        }
    }
}
