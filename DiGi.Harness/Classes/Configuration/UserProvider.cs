using DiGi.Core.Classes;
using DiGi.Harness.Enums;
using DiGi.Harness.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Harness.Classes
{
    /// <summary>
    /// A cloud service a user may connect with a key of their own.
    /// <para>The user picks a service from this list and never types an address, so the server cannot be told to call an arbitrary one. It holds no key and no model: both belong to the user's connection.</para>
    /// </summary>
    public class UserProvider : SerializableObject, IHarnessSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(DisplayName))]
        private readonly string? displayName;

        [JsonInclude, JsonPropertyName(nameof(Protocol))]
        private readonly Protocol protocol;

        [JsonInclude, JsonPropertyName(nameof(BaseUri))]
        private readonly string? baseUri;

        [JsonInclude, JsonPropertyName(nameof(KeyUri))]
        private readonly string? keyUri;

        [JsonInclude, JsonPropertyName(nameof(MaxTokens))]
        private readonly int maxTokens;

        [JsonInclude, JsonPropertyName(nameof(ReplayReasoning))]
        private readonly bool replayReasoning;

        [JsonInclude, JsonPropertyName(nameof(SendMaxCompletionTokens))]
        private readonly bool sendMaxCompletionTokens;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserProvider"/> class.
        /// </summary>
        /// <param name="name">The unique name a connection is stored with; renaming it makes the existing connections unusable.</param>
        /// <param name="displayName">The name shown to users.</param>
        /// <param name="protocol">The wire protocol.</param>
        /// <param name="baseUri">The base URI, in the form described at <see cref="ProviderConfiguration.BaseUri"/>.</param>
        /// <param name="keyUri">The page of the service where a user creates a key.</param>
        /// <param name="maxTokens">The maximum number of output tokens of one request; 0 uses the default. For a service whose models refuse the default.</param>
        /// <param name="replayReasoning">Whether the reasoning of earlier turns is sent back, as some OpenAI-compatible services require (see <see cref="ProviderConfiguration.ReplayReasoning"/>).</param>
        /// <param name="sendMaxCompletionTokens">Whether the output limit is sent as <c>max_completion_tokens</c> instead of <c>max_tokens</c> (OpenAI protocol only). OpenAI's newer models refuse <c>max_tokens</c>; most other services know only that one.</param>
        public UserProvider(
            string? name,
            string? displayName,
            Protocol protocol,
            string? baseUri,
            string? keyUri,
            int maxTokens,
            bool replayReasoning,
            bool sendMaxCompletionTokens = false)
        {
            this.name = name;
            this.displayName = displayName;
            this.protocol = protocol;
            this.baseUri = baseUri;
            this.keyUri = keyUri;
            this.maxTokens = maxTokens;
            this.replayReasoning = replayReasoning;
            this.sendMaxCompletionTokens = sendMaxCompletionTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserProvider"/> class by copying another instance.
        /// </summary>
        /// <param name="userProvider">The instance to copy from.</param>
        public UserProvider(UserProvider? userProvider)
            : base(userProvider)
        {
            if (userProvider is not null)
            {
                name = userProvider.name;
                displayName = userProvider.displayName;
                protocol = userProvider.protocol;
                baseUri = userProvider.baseUri;
                keyUri = userProvider.keyUri;
                maxTokens = userProvider.maxTokens;
                replayReasoning = userProvider.replayReasoning;
                sendMaxCompletionTokens = userProvider.sendMaxCompletionTokens;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserProvider"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read from.</param>
        public UserProvider(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the unique name a connection is stored with.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the name shown to users.
        /// </summary>
        [JsonIgnore]
        public string? DisplayName => displayName;

        /// <summary>
        /// Gets the wire protocol.
        /// </summary>
        [JsonIgnore]
        public Protocol Protocol => protocol;

        /// <summary>
        /// Gets the base URI.
        /// </summary>
        [JsonIgnore]
        public string? BaseUri => baseUri;

        /// <summary>
        /// Gets the page of the service where a user creates a key.
        /// </summary>
        [JsonIgnore]
        public string? KeyUri => keyUri;

        /// <summary>
        /// Gets the maximum number of output tokens of one request; 0 uses the default.
        /// </summary>
        [JsonIgnore]
        public int MaxTokens => maxTokens;

        /// <summary>
        /// Gets a value indicating whether the reasoning of earlier turns is sent back.
        /// </summary>
        [JsonIgnore]
        public bool ReplayReasoning => replayReasoning;

        /// <summary>
        /// Gets a value indicating whether the output limit is sent as <c>max_completion_tokens</c> instead of <c>max_tokens</c> (OpenAI protocol only).
        /// </summary>
        [JsonIgnore]
        public bool SendMaxCompletionTokens => sendMaxCompletionTokens;
    }
}
