using DiGi.Core.Classes;
using DiGi.Harness.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Harness.Classes
{
    /// <summary>
    /// The numbered secrets of the web server's ModelKeys.json file, which encrypt the API keys of users' AI models.
    /// <para>A new key is stored under the highest number so far; an older number is kept because what it sealed can still be opened. Every value is a secret: it must never be logged, printed, echoed in an error message or written to any diagnostic output. Only the numbers of the secrets are safe to show.</para>
    /// </summary>
    public class ModelKeySecrets : SerializableObject, IHarnessSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Secrets))]
        private readonly List<ModelKeySecret>? secrets;

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelKeySecrets"/> class.
        /// </summary>
        /// <param name="secrets">The numbered secrets; null or empty keeps no secret.</param>
        public ModelKeySecrets(IEnumerable<ModelKeySecret>? secrets)
        {
            this.secrets = secrets is null ? null : [.. secrets];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelKeySecrets"/> class by copying another instance.
        /// </summary>
        /// <param name="modelKeySecrets">The instance to copy from.</param>
        public ModelKeySecrets(ModelKeySecrets? modelKeySecrets)
            : base(modelKeySecrets)
        {
            if (modelKeySecrets is not null)
            {
                if (modelKeySecrets.secrets is not null)
                {
                    secrets = [];
                    foreach (ModelKeySecret modelKeySecret in modelKeySecrets.secrets)
                    {
                        if (Core.Query.Clone(modelKeySecret) is ModelKeySecret modelKeySecret_Temp)
                        {
                            secrets.Add(modelKeySecret_Temp);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelKeySecrets"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read from.</param>
        public ModelKeySecrets(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the numbered secrets; null or empty keeps no secret.
        /// </summary>
        [JsonIgnore]
        public IReadOnlyList<ModelKeySecret>? Secrets => secrets;
    }
}
