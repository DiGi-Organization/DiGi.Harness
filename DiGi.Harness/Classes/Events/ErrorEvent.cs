using DiGi.Harness.Enums;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Harness.Classes
{
    /// <summary>
    /// The turn failed; carries the category and a short, key-free message.
    /// </summary>
    public class ErrorEvent : HarnessEvent
    {
        [JsonInclude, JsonPropertyName(nameof(ErrorCategory))]
        private readonly ErrorCategory errorCategory;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        [JsonInclude, JsonPropertyName(nameof(RetryAfterSeconds))]
        private readonly int? retryAfterSeconds;

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorEvent"/> class.
        /// </summary>
        /// <param name="errorCategory">Why the turn failed.</param>
        /// <param name="message">A short, key-free description.</param>
        /// <param name="elapsedMilliseconds">The time elapsed since the turn started, in milliseconds.</param>
        /// <param name="retryAfterSeconds">How long the provider asks to wait before the next request, in seconds, when it says so.</param>
        public ErrorEvent(ErrorCategory errorCategory, string? message, double elapsedMilliseconds, int? retryAfterSeconds = null)
            : base(elapsedMilliseconds)
        {
            this.errorCategory = errorCategory;
            this.message = message;
            this.retryAfterSeconds = retryAfterSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorEvent"/> class by copying another instance.
        /// </summary>
        /// <param name="errorEvent">The instance to copy from.</param>
        public ErrorEvent(ErrorEvent? errorEvent)
            : base(errorEvent)
        {
            if (errorEvent is not null)
            {
                errorCategory = errorEvent.errorCategory;
                message = errorEvent.message;
                retryAfterSeconds = errorEvent.retryAfterSeconds;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorEvent"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read from.</param>
        public ErrorEvent(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets why the turn failed.
        /// </summary>
        [JsonIgnore]
        public ErrorCategory ErrorCategory => errorCategory;

        /// <summary>
        /// Gets a short, key-free description.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;

        /// <summary>
        /// Gets how long the provider asks to wait before the next request, in seconds, when it says so.
        /// </summary>
        [JsonIgnore]
        public int? RetryAfterSeconds => retryAfterSeconds;
    }
}
