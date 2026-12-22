using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Harness
{
    public static partial class Create
    {
        /// <summary>
        /// Loads the numbered secrets that seal the API keys of users' AI models from <c>ModelKeys.json</c>.
        /// <para>One file is read: <paramref name="path"/> when given; else the file the environment variable <see cref="Constants.ModelKey.EnvironmentVariableName"/> names; else <c>ModelKeys.json</c> in the application base directory, or in the working directory. A named file that is missing is not replaced by another one, so an old copy never seals a key.</para>
        /// <para>Fails closed: a missing or unreadable file, no secret at all, a number outside 1 to 32767 or used twice, or a secret that is not <see cref="Constants.ModelKey.SecretByteCount"/> bytes of Base64 answers null. The log names the path and the kind of failure, never the content.</para>
        /// </summary>
        /// <param name="path">An explicit path to the file, or null to use the default locations.</param>
        /// <returns>The secrets, or null when no usable file was read.</returns>
        public static Classes.ModelKeySecrets? ModelKeySecrets(string? path = null)
        {
            string? path_Resolved = null;
            if (!string.IsNullOrWhiteSpace(path))
            {
                path_Resolved = path;
            }
            else
            {
                string? path_Environment = Environment.GetEnvironmentVariable(Constants.ModelKey.EnvironmentVariableName);
                if (!string.IsNullOrWhiteSpace(path_Environment))
                {
                    path_Resolved = path_Environment;
                }
                else
                {
                    List<string> paths =
                    [
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.FileName.ModelKeys),
                        Path.Combine(Directory.GetCurrentDirectory(), Constants.FileName.ModelKeys)
                    ];
                    path_Resolved = paths.Find(File.Exists);
                }
            }

            if (path_Resolved is null || !File.Exists(path_Resolved))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "ModelKeySecrets: no {Path} found - no secrets are loaded.", path_Resolved ?? "(none)");
                return null;
            }

            try
            {
                if (JsonNode.Parse(File.ReadAllText(path_Resolved)) is not JsonObject jsonObject)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "ModelKeySecrets: {Path} is not a JSON object - no secrets are loaded.", path_Resolved);
                    return null;
                }

                string? typeName_ModelKeySecrets = Core.Query.FullTypeName(typeof(Classes.ModelKeySecrets));

                jsonObject[Core.Constants.Serialization.PropertyName.Type] = typeName_ModelKeySecrets;
                SetTypeName(jsonObject[nameof(Classes.ModelKeySecrets.Secrets)], Core.Query.FullTypeName(typeof(Classes.ModelKeySecret)));

                Classes.ModelKeySecrets modelKeySecrets = new(jsonObject);

                if (modelKeySecrets.Secrets is null || modelKeySecrets.Secrets.Count == 0)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "ModelKeySecrets: {Path} holds no secret - no secrets are loaded.", path_Resolved);
                    return null;
                }

                HashSet<int> versions = [];
                foreach (Classes.ModelKeySecret? modelKeySecret in modelKeySecrets.Secrets)
                {
                    if (modelKeySecret is null)
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "ModelKeySecrets: {Path} holds a null secret - no secrets are loaded.", path_Resolved);
                        return null;
                    }

                    if (modelKeySecret.Version < 1 || modelKeySecret.Version > short.MaxValue)
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "ModelKeySecrets: {Path} holds a secret numbered outside 1 to {MaxVersion} - no secrets are loaded.", path_Resolved, short.MaxValue);
                        return null;
                    }

                    if (!versions.Add(modelKeySecret.Version))
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "ModelKeySecrets: {Path} holds a secret numbered {Version} twice - no secrets are loaded.", path_Resolved, modelKeySecret.Version);
                        return null;
                    }

                    if (modelKeySecret.Secret is null)
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "ModelKeySecrets: {Path} holds a secret without a value - no secrets are loaded.", path_Resolved);
                        return null;
                    }

                    byte[] bytes_Secret = System.Convert.FromBase64String(modelKeySecret.Secret);
                    if (bytes_Secret.Length != Constants.ModelKey.SecretByteCount)
                    {
                        CryptographicOperations.ZeroMemory(bytes_Secret);
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "ModelKeySecrets: {Path} holds a secret that is not {ByteCount} bytes - no secrets are loaded.", path_Resolved, Constants.ModelKey.SecretByteCount);
                        return null;
                    }

                    CryptographicOperations.ZeroMemory(bytes_Secret);
                }

                Serilog.Modify.Log("ModelKeySecrets: {Path} loaded ({Count} secrets).", path_Resolved, modelKeySecrets.Secrets.Count);
                return modelKeySecrets;
            }
            catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException or InvalidOperationException or FormatException or NotSupportedException or ArgumentException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "ModelKeySecrets: {Path} could not be read ({Error}) - no secrets are loaded.", path_Resolved, exception.GetType().Name);
                return null;
            }

            static void SetTypeName(JsonNode? jsonNode, string? typeName)
            {
                if (jsonNode is not JsonArray jsonArray)
                {
                    return;
                }

                foreach (JsonNode? jsonNode_Item in jsonArray)
                {
                    if (jsonNode_Item is JsonObject jsonObject_Item)
                    {
                        jsonObject_Item[Core.Constants.Serialization.PropertyName.Type] = typeName;
                    }
                }
            }
        }
    }
}
