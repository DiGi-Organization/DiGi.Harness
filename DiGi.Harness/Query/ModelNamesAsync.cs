using DiGi.Harness.Classes;
using DiGi.Harness.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness
{
    public static partial class Query
    {
        /// <summary>
        /// Asks a service which models a user's key may use (<c>GET /v1/models</c> for Anthropic, <c>GET {base}/models</c> for an OpenAI-compatible service).
        /// <para>A name with a control character or longer than <see cref="Constants.Default.MaxModelNameCharacters"/> is left out: names come from the service and are shown to a person. The key is used for this call only and is never logged.</para>
        /// </summary>
        /// <param name="httpClient">The client; it must not follow redirects.</param>
        /// <param name="userProvider">The service, whose base address must be <c>https</c>.</param>
        /// <param name="key">The user's key.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The names in the order of the service, or the kind of the failure.</returns>
        public static async Task<ModelNamesResult> ModelNamesAsync(this HttpClient? httpClient, UserProvider? userProvider, string? key, CancellationToken cancellationToken = default)
        {
            if (httpClient is null || userProvider is null || userProvider.Protocol == Protocol.Undefined || !Uri.TryCreate(userProvider.BaseUri, UriKind.Absolute, out Uri? uri) || uri.Scheme != Uri.UriSchemeHttps)
            {
                return new ModelNamesResult(null, Enums.ErrorCategory.InvalidConfiguration);
            }

            // A line break would not go into a header, so such a key is refused before it is used.
            if (string.IsNullOrWhiteSpace(key) || key.Any(char.IsControl))
            {
                return new ModelNamesResult(null, Enums.ErrorCategory.KeyRefused);
            }

            bool anthropic = userProvider.Protocol == Protocol.Anthropic;
            string address = string.Concat(userProvider.BaseUri!.TrimEnd('/'), "/", anthropic ? Constants.Anthropic.ModelsPath : Constants.OpenAI.ModelsPath);

            List<string> result = [];
            HashSet<string> names = new(StringComparer.Ordinal);
            string? lastId = null;
            for (int i = 0; i < Constants.Default.MaxModelListPages; i++)
            {
                using HttpRequestMessage httpRequestMessage = new(HttpMethod.Get, lastId is null ? address : string.Concat(address, "&after_id=", Uri.EscapeDataString(lastId)));
                if (anthropic)
                {
                    httpRequestMessage.Headers.TryAddWithoutValidation("x-api-key", key);
                    httpRequestMessage.Headers.TryAddWithoutValidation("anthropic-version", Constants.Anthropic.Version);
                }
                else
                {
                    httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
                }

                int statusCode;
                string text;
                try
                {
                    using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
                    statusCode = (int)httpResponseMessage.StatusCode;
                    text = await httpResponseMessage.Content.TextAsync(Constants.Default.MaxModelListBytes, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or IOException)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: provider {Provider} gave no list of models ({Error}).", userProvider.Name ?? string.Empty, exception.GetType().Name);
                    return new ModelNamesResult(null, Enums.ErrorCategory.Unavailable);
                }

                if (statusCode is < 200 or >= 300)
                {
                    ErrorCategory errorCategory = text.ErrorCategory(statusCode);
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: provider {Provider} answered the list of models with {StatusCode} ({ErrorCategory}).", userProvider.Name ?? string.Empty, statusCode, errorCategory);
                    return new ModelNamesResult(null, errorCategory);
                }

                JsonObject? jsonObject = null;
                try
                {
                    jsonObject = JsonNode.Parse(text) as JsonObject;
                }
                catch (JsonException)
                {
                }

                if (jsonObject?["data"] is not JsonArray jsonArray)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: provider {Provider} answered the list of models with something else.", userProvider.Name ?? string.Empty);
                    return new ModelNamesResult(null, Enums.ErrorCategory.UpstreamFault);
                }

                foreach (JsonNode? jsonNode in jsonArray)
                {
                    if (result.Count < Constants.Default.MaxModelNames && (jsonNode as JsonObject)?["id"] is JsonValue jsonValue && jsonValue.TryGetValue(out string? name) && !string.IsNullOrWhiteSpace(name) && name.Length <= Constants.Default.MaxModelNameCharacters && !name.Any(char.IsControl) && names.Add(name))
                    {
                        result.Add(name);
                    }
                }

                string? lastId_Next = jsonObject["has_more"] is JsonValue jsonValue_More && jsonValue_More.TryGetValue(out bool hasMore) && hasMore && jsonObject["last_id"] is JsonValue jsonValue_Id && jsonValue_Id.TryGetValue(out string? id) ? id : null;
                if (!anthropic || string.IsNullOrEmpty(lastId_Next) || lastId_Next == lastId || result.Count >= Constants.Default.MaxModelNames)
                {
                    break;
                }

                lastId = lastId_Next;
            }

            return new ModelNamesResult(result, Enums.ErrorCategory.Undefined);
        }
    }
}
