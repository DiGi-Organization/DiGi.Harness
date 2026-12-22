using DiGi.Core.Classes;
using DiGi.Harness.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Harness.Classes
{
    /// <summary>
    /// One numbered secret of the web server's ModelKeys.json file, which encrypts the API keys of users' AI models.
    /// <para>The value is a secret: it must never be logged, printed, echoed in an error message or written to any diagnostic output. Only the number of the secret is safe to show.</para>
    /// </summary>
    public class ModelKeySecret : SerializableObject, IHarnessSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly int version;

        [JsonInclude, JsonPropertyName(nameof(Secret))]
        private readonly string? secret;

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelKeySecret"/> class.
        /// </summary>
        /// <param name="version">The number of the secret, from 1; a higher number replaces a lower one.</param>
        /// <param name="secret">32 random bytes as Base64; the value is a secret and must never be logged.</param>
        public ModelKeySecret(int version, string? secret)
        {
            this.version = version;
            this.secret = secret;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelKeySecret"/> class by copying another instance.
        /// </summary>
        /// <param name="modelKeySecret">The instance to copy from.</param>
        public ModelKeySecret(ModelKeySecret? modelKeySecret)
            : base(modelKeySecret)
        {
            if (modelKeySecret is not null)
            {
                version = modelKeySecret.version;
                secret = modelKeySecret.secret;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelKeySecret"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read from.</param>
        public ModelKeySecret(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the number of the secret, from 1.
        /// </summary>
        [JsonIgnore]
        public int Version => version;

        /// <summary>
        /// Gets 32 random bytes as Base64; the value is a secret and must never be logged.
        /// </summary>
        [JsonIgnore]
        public string? Secret => secret;
    }
}
