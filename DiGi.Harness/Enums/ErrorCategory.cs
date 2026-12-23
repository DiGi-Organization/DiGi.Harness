namespace DiGi.Harness.Enums
{
    /// <summary>
    /// Why a turn did not finish normally.
    /// </summary>
    public enum ErrorCategory
    {
        /// <summary>
        /// No error.
        /// </summary>
        Undefined,

        /// <summary>
        /// The provider gave no answer (unreachable, timed out, or the connection dropped); the WebAPI equivalent is 503.
        /// </summary>
        Unavailable,

        /// <summary>
        /// The provider answered with a failure status or an error event; the WebAPI equivalent is 502.
        /// </summary>
        UpstreamFault,

        /// <summary>
        /// The provider declined the request.
        /// </summary>
        Refusal,

        /// <summary>
        /// The answer was cut off at the maximum number of output tokens.
        /// </summary>
        MaxTokens,

        /// <summary>
        /// The model kept calling tools beyond the configured iteration limit.
        /// </summary>
        MaxToolIterations,

        /// <summary>
        /// The provider configuration is incomplete (no base URI, model or protocol).
        /// </summary>
        InvalidConfiguration,

        /// <summary>
        /// The provider refused the API key (missing, wrong, revoked or without the needed permission).
        /// </summary>
        KeyRefused,

        /// <summary>
        /// A limit of the account at the provider is reached: a quota, a spending limit, or no credit left. Requests per minute are <see cref="TooManyRequests"/>.
        /// </summary>
        LimitReached,

        /// <summary>
        /// The answer was larger than the harness accepts and was dropped.
        /// </summary>
        AnswerTooLong,

        /// <summary>
        /// The account's own daily limit at the host is used up, as opposed to a limit at the provider (<see cref="LimitReached"/>).
        /// </summary>
        DailyLimit,

        /// <summary>
        /// The provider no longer offers the model, or never did.
        /// </summary>
        ModelNotFound,

        /// <summary>
        /// The provider asks to wait: too many requests in a short time, as opposed to a limit or credit that is used up (<see cref="LimitReached"/>).
        /// </summary>
        TooManyRequests,

        /// <summary>
        /// The host itself failed; nothing is known to be wrong at the provider.
        /// </summary>
        HostFault,

        /// <summary>
        /// The provider refuses this request itself, for example because the conversation is too long for the model or the region is not served; sending it again does not help.
        /// </summary>
        RequestRefused,
    }
}
