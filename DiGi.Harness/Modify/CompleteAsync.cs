using DiGi.Harness.Classes;
using DiGi.Harness.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness
{
    public static partial class Modify
    {
        /// <summary>
        /// Sends one streamed model request and reads the response to its end, emitting text and thinking events as they arrive.
        /// <para>Failures are returned, not thrown: no answer (connection failure, timeout, a dropped stream) is <see cref="ErrorCategory.Unavailable"/>; a failure status or an error event inside the stream is <see cref="ErrorCategory.KeyRefused"/>, <see cref="ErrorCategory.LimitReached"/>, <see cref="ErrorCategory.TooManyRequests"/>, <see cref="ErrorCategory.ModelNotFound"/>, <see cref="ErrorCategory.RequestRefused"/> or otherwise <see cref="ErrorCategory.UpstreamFault"/>; an answer above <see cref="Constants.Default.MaxAnswerCharacters"/> is <see cref="ErrorCategory.AnswerTooLong"/> and is dropped. Error messages quote at most a short part of the upstream body, and keys are removed from it (<see cref="Query.WithoutKey(string?, string?)"/>). Only a requested cancellation is rethrown.</para>
        /// <para>The client must not follow redirects: .NET would pass the <c>x-api-key</c> header and the conversation on to the other address. A redirect is then a failure status like any other.</para>
        /// </summary>
        /// <param name="httpClient">The HTTP client; its timeout bounds the whole request.</param>
        /// <param name="providerConfiguration">The provider.</param>
        /// <param name="body">The request body for the provider's protocol.</param>
        /// <param name="func">The handler receiving text and thinking events, or null.</param>
        /// <param name="stopwatch">The stopwatch of the turn, used to stamp events; null stamps zero.</param>
        /// <param name="action_Usage">Called with the reported or estimated tokens (<see cref="Query.EstimatedUsage(CompletionState?, JsonObject?)"/>) when the request is cancelled, before the cancellation is rethrown, or null. Every other outcome carries its tokens in the result.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The completion result.</returns>
        public static async Task<CompletionResult> CompleteAsync(this HttpClient? httpClient, ProviderConfiguration? providerConfiguration, JsonObject? body, Func<HarnessEvent, CancellationToken, Task>? func, Stopwatch? stopwatch, Action<Usage>? action_Usage = null, CancellationToken cancellationToken = default)
        {
            if (httpClient is null || providerConfiguration is null)
            {
                return new CompletionResult(null, StopReason.Undefined, null, ErrorCategory.InvalidConfiguration, "No HTTP client or provider.");
            }

            using HttpRequestMessage? httpRequestMessage = Create.HttpRequestMessage(providerConfiguration, body);
            if (httpRequestMessage is null)
            {
                return new CompletionResult(null, StopReason.Undefined, null, ErrorCategory.InvalidConfiguration, string.Concat("Provider '", providerConfiguration.Name, "' is not usable (protocol, base URI or model missing, or disabled)."));
            }

            HttpResponseMessage httpResponseMessage;
            try
            {
                httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // The provider may already be reading the request.
                action_Usage?.Invoke(Query.EstimatedUsage(null, body));
                throw;
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or IOException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: provider {Provider} gave no answer ({Error}).", providerConfiguration.Name ?? string.Empty, exception.GetType().Name);
                return new CompletionResult(null, StopReason.Undefined, null, ErrorCategory.Unavailable, string.Concat("The model provider did not answer (", exception is TaskCanceledException ? "timeout" : exception.GetType().Name, ")."));
            }

            using (httpResponseMessage)
            {
                if (!httpResponseMessage.IsSuccessStatusCode)
                {
                    string text = string.Empty;
                    try
                    {
                        text = await httpResponseMessage.Content.TextAsync(Constants.Default.MaxErrorBytes, cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception exception) when (exception is HttpRequestException or IOException or TaskCanceledException)
                    {
                    }

                    string? message = null;
                    try
                    {
                        // Google wraps the error object in an array; some local servers send the error as a plain string.
                        JsonNode? jsonNode = JsonNode.Parse(text);
                        JsonObject? jsonObject_Body = (jsonNode is JsonArray jsonArray && jsonArray.Count != 0 ? jsonArray[0] : jsonNode) as JsonObject;
                        message = ((jsonObject_Body?["error"] as JsonObject)?["message"] ?? jsonObject_Body?["message"] ?? jsonObject_Body?["error"]) is JsonValue jsonValue && jsonValue.TryGetValue(out string? message_Temp) ? message_Temp : null;
                    }
                    catch (JsonException)
                    {
                    }

                    int statusCode = (int)httpResponseMessage.StatusCode;
                    message = statusCode is >= 300 and < 400 ? "a redirect to another address, which is not followed. Correct the address of the provider." : ErrorText(message ?? text);

                    ErrorCategory errorCategory = Query.ErrorCategory(text, statusCode);
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: provider {Provider} answered {StatusCode} ({ErrorCategory}).", providerConfiguration.Name ?? string.Empty, statusCode, errorCategory);

                    // Retry-After is either a number of seconds or a moment.
                    TimeSpan? timeSpan = httpResponseMessage.Headers.RetryAfter?.Delta ?? (httpResponseMessage.Headers.RetryAfter?.Date - DateTimeOffset.UtcNow);
                    int? retryAfterSeconds = timeSpan is TimeSpan timeSpan_Temp && timeSpan_Temp > TimeSpan.Zero && timeSpan_Temp.TotalSeconds <= int.MaxValue ? (int)Math.Ceiling(timeSpan_Temp.TotalSeconds) : errorCategory == ErrorCategory.TooManyRequests ? text.RetryAfterSeconds() : null;

                    return new CompletionResult(null, StopReason.Undefined, null, errorCategory, string.Concat(ErrorTitle(errorCategory, "The model provider answered with an error"), " (", statusCode.ToString(System.Globalization.CultureInfo.InvariantCulture), "): ", message), retryAfterSeconds);
                }

                CompletionState completionState = new(providerConfiguration.Protocol);
                try
                {
                    using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                    await stream.ReadServerSentEventsAsync(async (serverSentEvent, cancellationToken_Event) =>
                    {
                        if (string.IsNullOrWhiteSpace(serverSentEvent.Data) || serverSentEvent.Data == Constants.OpenAI.Done)
                        {
                            return;
                        }

                        JsonObject? jsonObject;
                        try
                        {
                            jsonObject = JsonNode.Parse(serverSentEvent.Data) as JsonObject;
                        }
                        catch (JsonException)
                        {
                            return;
                        }

                        double elapsedMilliseconds = stopwatch?.Elapsed.TotalMilliseconds ?? 0;
                        List<HarnessEvent> harnessEvents = providerConfiguration.Protocol == Protocol.Anthropic
                            ? completionState.Update_Anthropic(jsonObject, elapsedMilliseconds)
                            : completionState.Update_OpenAI(jsonObject, elapsedMilliseconds);

                        if (completionState.ContentStates.Count > Constants.Default.MaxAnswerBlocks || completionState.Characters() > Constants.Default.MaxAnswerCharacters)
                        {
                            throw new InvalidDataException("The answer is larger than the limit.");
                        }

                        if (func is not null)
                        {
                            foreach (HarnessEvent harnessEvent in harnessEvents)
                            {
                                await func(harnessEvent, cancellationToken_Event).ConfigureAwait(false);
                            }
                        }
                    }, Constants.Default.MaxEventCharacters, Constants.Default.MaxStreamBytes, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    action_Usage?.Invoke(completionState.EstimatedUsage(body));
                    throw;
                }
                catch (InvalidDataException)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: the answer of provider {Provider} exceeded the size limit and was dropped.", providerConfiguration.Name ?? string.Empty);
                    return new CompletionResult(null, StopReason.Undefined, completionState.EstimatedUsage(body), ErrorCategory.AnswerTooLong, "The answer of the model was too long and was stopped. Ask for a shorter answer.");
                }
                catch (Exception exception) when (exception is HttpRequestException or IOException or TaskCanceledException)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: stream from provider {Provider} broke off ({Error}).", providerConfiguration.Name ?? string.Empty, exception.GetType().Name);
                    return new CompletionResult(null, StopReason.Undefined, completionState.EstimatedUsage(body), ErrorCategory.Unavailable, "The connection to the model provider dropped while the answer was streaming.");
                }

                Usage usage = new(completionState.InputTokens, completionState.OutputTokens, completionState.CacheReadInputTokens, completionState.CacheCreationInputTokens);

                if (!string.IsNullOrEmpty(completionState.ErrorMessage))
                {
                    ErrorCategory errorCategory = Query.ErrorCategory(completionState.ErrorJson, completionState.ErrorStatusCode);
                    return new CompletionResult(null, completionState.StopReason, usage, errorCategory, string.Concat(ErrorTitle(errorCategory, "The model provider reported an error"), ": ", ErrorText(completionState.ErrorMessage)));
                }

                return new CompletionResult(Convert.ToHarness_Message(completionState), completionState.StopReason, usage, ErrorCategory.Undefined, completionState.RefusalMessage is null ? null : ErrorText(completionState.RefusalMessage));
            }

            string ErrorText(string text)
            {
                string result = Query.WithoutKey(text, Query.ApiKey(providerConfiguration)) ?? string.Empty;
                return result.Length > Constants.Default.MaxErrorCharacters ? string.Concat(result[..Constants.Default.MaxErrorCharacters], "…") : result;
            }

            static string ErrorTitle(ErrorCategory errorCategory, string title)
            {
                return errorCategory switch
                {
                    ErrorCategory.KeyRefused => "The model provider refused the key",
                    ErrorCategory.LimitReached => "The limit or the credit at the model provider is used up",
                    ErrorCategory.TooManyRequests => "The model provider asks to wait",
                    ErrorCategory.ModelNotFound => "The model provider does not offer this model",
                    ErrorCategory.RequestRefused => "The model provider refused the request",
                    _ => title,
                };
            }
        }
    }
}
