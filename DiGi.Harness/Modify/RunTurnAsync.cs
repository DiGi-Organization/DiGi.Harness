using DiGi.Harness.Classes;
using DiGi.Harness.Enums;
using DiGi.Harness.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Harness
{
    public static partial class Modify
    {
        /// <summary>
        /// Runs one turn of the agent loop on a conversation whose last message is the user's: requests the model, runs the tools it calls, returns their results, and repeats until the model answers without calling a tool.
        /// <para>Events are handed to <paramref name="func"/> one at a time, never concurrently. Every step emits <see cref="StepStartedEvent"/> and <see cref="UsageEvent"/>; every tool call emits <see cref="ToolCallStartedEvent"/> and <see cref="ToolCallCompletedEvent"/>; the turn always ends with <see cref="TurnCompletedEvent"/>, preceded by <see cref="ErrorEvent"/> when it failed.</para>
        /// <para><b>Iteration limit.</b> After <see cref="RunOptions.MaxToolIterations"/> steps in which the model called tools, it gets one more step (so <see cref="TurnResult.Steps"/> is the limit plus one) with the tools still offered but tool use turned off (<see cref="ToolChoice.None"/>) and <see cref="Constants.Default.FinalStepPrompt"/> appended to the system prompt; that request's prompt differs from the cached one. A text answer ends the turn without an error. When that step fails at the provider, or the model calls a tool anyway, the turn ends with <see cref="ErrorCategory.MaxToolIterations"/>; a refusal or a cut-off answer keeps its own category, and so do a refused key, a reached limit, a rate limit (its <c>Retry-After</c> seconds kept), a missing model and a daily limit (with the message of the usage callback).</para>
        /// <para>The conversation never ends with an unanswered tool call: tool calls the loop does not run (output cut off, a refusal, a tool call in the final step, a cancellation) get error results. Tool calls of one step run in parallel and their results go back in one message; calls beyond <see cref="Constants.Default.MaxToolCallsPerStep"/> in one step are not run, emit no events and get an error result. A tool input that is not a JSON object, or lacks a property the schema requires, is answered with an error result without running the tool. Results longer than <see cref="RunOptions.MaxToolResultCharacters"/> are truncated with a note. Only a requested cancellation is rethrown.</para>
        /// </summary>
        /// <param name="conversation">The conversation; the turn's messages are appended to it.</param>
        /// <param name="httpClient">The HTTP client used for the model requests.</param>
        /// <param name="providerConfiguration">The provider; it must be the one the conversation is locked to.</param>
        /// <param name="tools">The tools offered to the model, or null for none.</param>
        /// <param name="runOptions">The system prompt and limits, or null for the defaults.</param>
        /// <param name="func">The handler receiving the turn's events, or null.</param>
        /// <param name="func_Usage">Called with the tokens of every model request, or null. A request that was cancelled or broke off is included with the tokens known or estimated so far; the token it is then given is not cancelled. It answers null to go on, or the message the turn is to be stopped with, as when a daily budget is used up: tool calls still waiting then get error results and the turn ends with <see cref="ErrorCategory.DailyLimit"/>. A text answer that needs no further request is kept and ends the turn without an error.</param>
        /// <param name="cancellationToken">The token that cancels the turn.</param>
        /// <returns>The outcome of the turn.</returns>
        public static async Task<TurnResult> RunTurnAsync(
            this Conversation? conversation,
            HttpClient? httpClient,
            ProviderConfiguration? providerConfiguration,
            IEnumerable<ITool>? tools,
            RunOptions? runOptions,
            Func<HarnessEvent, CancellationToken, Task>? func,
            Func<Usage, CancellationToken, Task<string?>>? func_Usage = null,
            CancellationToken cancellationToken = default)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            using SemaphoreSlim semaphoreSlim = new(1, 1);

            RunOptions runOptions_Temp = runOptions ?? new RunOptions();
            int maxToolIterations = runOptions_Temp.MaxToolIterations > 0 ? runOptions_Temp.MaxToolIterations : Constants.Default.MaxToolIterations;
            int maxToolResultCharacters = runOptions_Temp.MaxToolResultCharacters > 0 ? runOptions_Temp.MaxToolResultCharacters : Constants.Default.MaxToolResultCharacters;

            Dictionary<string, ITool> tools_ByName = new(StringComparer.Ordinal);
            if (tools is not null)
            {
                foreach (ITool tool in tools)
                {
                    if (tool?.ToolDefinition?.Name is string name && !tools_ByName.ContainsKey(name))
                    {
                        tools_ByName[name] = tool;
                    }
                }
            }

            List<ToolDefinition> toolDefinitions = [.. tools_ByName.Values.Select(x => x.ToolDefinition)];

            int steps = 0;
            int toolCalls = 0;
            int inputTokens = 0;
            int outputTokens = 0;
            int cacheReadInputTokens = 0;
            int cacheCreationInputTokens = 0;
            StopReason stopReason = StopReason.Undefined;
            ErrorCategory errorCategory = ErrorCategory.Undefined;
            string? errorMessage = null;
            int? retryAfterSeconds = null;

            if (conversation is null || httpClient is null || providerConfiguration is null || !Query.IsUsable(providerConfiguration))
            {
                errorCategory = ErrorCategory.InvalidConfiguration;
                errorMessage = "The conversation, HTTP client or provider is missing, or the provider is not usable.";
            }
            else
            {
                string errorMessage_MaxToolIterations = string.Concat("The model kept calling tools after ", maxToolIterations.ToString(CultureInfo.InvariantCulture), " steps; the turn was stopped.");

                // After the last tool step the model gets one more request with tool use turned off, so the user gets what was found instead of only an error (DiGi.Harness#6).
                bool finalStep = false;

                while (true)
                {
                    if (steps >= maxToolIterations)
                    {
                        finalStep = true;
                    }

                    steps++;
                    await EmitAsync(new StepStartedEvent(steps, Milliseconds())).ConfigureAwait(false);

                    ToolChoice toolChoice = finalStep ? ToolChoice.None : ToolChoice.Auto;
                    string? systemPrompt = finalStep ? (string.IsNullOrWhiteSpace(runOptions_Temp.SystemPrompt) ? Constants.Default.FinalStepPrompt : string.Concat(runOptions_Temp.SystemPrompt, "\n\n", Constants.Default.FinalStepPrompt)) : runOptions_Temp.SystemPrompt;

                    JsonObject? body = providerConfiguration.Protocol == Protocol.Anthropic
                        ? conversation.ToAnthropic_JsonObject(providerConfiguration, toolDefinitions, systemPrompt, toolChoice)
                        : conversation.ToOpenAI_JsonObject(providerConfiguration, toolDefinitions, systemPrompt, toolChoice);

                    Usage? usage_Cancelled = null;
                    CompletionResult completionResult;
                    try
                    {
                        completionResult = await httpClient.CompleteAsync(providerConfiguration, body, (harnessEvent, cancellationToken_Event) => EmitAsync(harnessEvent), stopwatch, x => usage_Cancelled = x, cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        // The provider bills a stopped answer too.
                        if (func_Usage is not null && usage_Cancelled is not null)
                        {
                            await func_Usage(usage_Cancelled, CancellationToken.None).ConfigureAwait(false);
                        }

                        throw;
                    }

                    stopReason = completionResult.StopReason;
                    string? message_Stop = null;
                    if (completionResult.Usage is Usage usage)
                    {
                        inputTokens += usage.InputTokens;
                        outputTokens += usage.OutputTokens;
                        cacheReadInputTokens += usage.CacheReadInputTokens;
                        cacheCreationInputTokens += usage.CacheCreationInputTokens;

                        // Counted before the event is sent: sending throws when the turn is cancelled, and the tokens are spent all the same.
                        if (func_Usage is not null)
                        {
                            message_Stop = await func_Usage(usage, CancellationToken.None).ConfigureAwait(false);
                        }

                        await EmitAsync(new UsageEvent(usage, Milliseconds())).ConfigureAwait(false);
                    }

                    if (completionResult.ErrorCategory != ErrorCategory.Undefined || completionResult.Message is null)
                    {
                        errorCategory = completionResult.ErrorCategory == ErrorCategory.Undefined ? ErrorCategory.UpstreamFault : completionResult.ErrorCategory;
                        errorMessage = completionResult.ErrorMessage ?? "The model provider returned no message.";
                        retryAfterSeconds = completionResult.RetryAfterSeconds;

                        if (finalStep)
                        {
                            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: the tool-less final step failed ({ErrorCategory}: {ErrorMessage}).", errorCategory, errorMessage);

                            // The budget was spent, yet the failure is one the user can act on: its own category and message stay.
                            if (message_Stop is not null)
                            {
                                errorCategory = ErrorCategory.DailyLimit;
                                errorMessage = message_Stop;
                            }
                            else if (errorCategory != ErrorCategory.KeyRefused
                                && errorCategory != ErrorCategory.LimitReached
                                && errorCategory != ErrorCategory.TooManyRequests
                                && errorCategory != ErrorCategory.ModelNotFound)
                            {
                                errorCategory = ErrorCategory.MaxToolIterations;
                                errorMessage = errorMessage_MaxToolIterations;
                            }
                        }

                        break;
                    }

                    Message message = completionResult.Message;
                    List<ToolUseContent> toolUseContents = message.Contents?.OfType<ToolUseContent>().ToList() ?? [];

                    if (message.Contents is not null && message.Contents.Count != 0)
                    {
                        conversation.Add(message);
                    }

                    if (stopReason == StopReason.Refusal)
                    {
                        errorCategory = ErrorCategory.Refusal;
                        errorMessage = string.IsNullOrWhiteSpace(completionResult.ErrorMessage) ? "The model provider declined the request." : string.Concat("The model provider declined the request: ", completionResult.ErrorMessage);
                    }
                    else if (stopReason == StopReason.MaxTokens)
                    {
                        errorCategory = ErrorCategory.MaxTokens;
                        errorMessage = "The answer reached the maximum number of output tokens and was cut off.";
                    }

                    if (toolUseContents.Count == 0)
                    {
                        if (finalStep && errorCategory == ErrorCategory.Undefined)
                        {
                            Serilog.Modify.Log("Harness: the tool budget of {MaxToolIterations} steps was used; the model answered without tools.", maxToolIterations);
                        }

                        break;
                    }

                    if (finalStep && errorCategory == ErrorCategory.Undefined)
                    {
                        // The provider ignored tool_choice: none (some OpenAI-compatible servers do).
                        errorCategory = ErrorCategory.MaxToolIterations;
                        errorMessage = errorMessage_MaxToolIterations;
                    }

                    if (errorCategory == ErrorCategory.Undefined && message_Stop is not null)
                    {
                        errorCategory = ErrorCategory.DailyLimit;
                        errorMessage = message_Stop;
                    }

                    if (errorCategory != ErrorCategory.Undefined)
                    {
                        conversation.Add(new Message(Role.User, toolUseContents.ConvertAll<IContent>(x => new ToolResultContent(x.Id, string.Concat("Not run: ", errorMessage), true))));
                        break;
                    }

                    List<ToolUseContent> toolUseContents_Run = toolUseContents;
                    if (toolUseContents.Count > Constants.Default.MaxToolCallsPerStep)
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Harness: the model made {Count} tool calls in one step; the first {MaxToolCallsPerStep} run.", toolUseContents.Count, Constants.Default.MaxToolCallsPerStep);
                        toolUseContents_Run = toolUseContents.GetRange(0, Constants.Default.MaxToolCallsPerStep);
                    }

                    ToolResultContent[] toolResultContents;
                    try
                    {
                        toolResultContents = await Task.WhenAll(toolUseContents_Run.ConvertAll(InvokeAsync)).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        conversation.Add(new Message(Role.User, toolUseContents.ConvertAll<IContent>(x => new ToolResultContent(x.Id, "Not run: the user cancelled the turn.", true))));
                        throw;
                    }

                    toolCalls += toolResultContents.Length;
                    conversation.Add(new Message(Role.User,
                    [
                        .. toolResultContents,
                        .. toolUseContents.Skip(toolUseContents_Run.Count).Select(x => new ToolResultContent(x.Id, string.Concat("Not run: too many calls in one step, at most ", Constants.Default.MaxToolCallsPerStep.ToString(CultureInfo.InvariantCulture), " are run. Make the call again in the next step if it is still needed."), true)),
                    ]));
                }
            }

            TurnResult turnResult = new(stopReason, errorCategory, errorMessage, steps, toolCalls, new Usage(inputTokens, outputTokens, cacheReadInputTokens, cacheCreationInputTokens), Milliseconds());

            Serilog.Modify.Log(
                "Harness: turn finished (Provider={Provider}, Model={Model}, Steps={Steps}, ToolCalls={ToolCalls}, InputTokens={InputTokens}, CacheReadInputTokens={CacheReadInputTokens}, OutputTokens={OutputTokens}, Milliseconds={Milliseconds}, Error={ErrorCategory}).",
                providerConfiguration?.Name ?? string.Empty,
                providerConfiguration?.Model ?? string.Empty,
                steps,
                toolCalls,
                inputTokens,
                cacheReadInputTokens,
                outputTokens,
                Math.Round(turnResult.TotalMilliseconds),
                errorCategory);

            if (errorCategory != ErrorCategory.Undefined)
            {
                await EmitAsync(new ErrorEvent(errorCategory, errorMessage, Milliseconds(), retryAfterSeconds)).ConfigureAwait(false);
            }

            await EmitAsync(new TurnCompletedEvent(turnResult, Milliseconds())).ConfigureAwait(false);

            return turnResult;

            double Milliseconds()
            {
                return stopwatch.Elapsed.TotalMilliseconds;
            }

            async Task EmitAsync(HarnessEvent harnessEvent)
            {
                if (func is null)
                {
                    return;
                }

                await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
                try
                {
                    await func(harnessEvent, cancellationToken).ConfigureAwait(false);
                }
                finally
                {
                    semaphoreSlim.Release();
                }
            }

            async Task<ToolResultContent> InvokeAsync(ToolUseContent toolUseContent)
            {
                double milliseconds_Start = Milliseconds();
                await EmitAsync(new ToolCallStartedEvent(toolUseContent.Id, toolUseContent.Name, toolUseContent.InputJson, milliseconds_Start)).ConfigureAwait(false);

                ToolResultContent toolResultContent;
                JsonObject? input = Query.Input(toolUseContent);
                if (toolUseContent.Name is null || !tools_ByName.TryGetValue(toolUseContent.Name, out ITool? tool))
                {
                    toolResultContent = new ToolResultContent(toolUseContent.Id, string.Concat("Unknown tool '", toolUseContent.Name, "'. Available tools: ", string.Join(", ", tools_ByName.Keys), "."), true);
                }
                else if (input is null)
                {
                    toolResultContent = new ToolResultContent(toolUseContent.Id, "The tool input is not a valid JSON object. Call the tool again with a complete JSON object.", true);
                }
                else if (MissingProperties(tool.ToolDefinition, input) is string missing)
                {
                    toolResultContent = new ToolResultContent(toolUseContent.Id, string.Concat("The tool input lacks required properties: ", missing, "."), true);
                }
                else
                {
                    try
                    {
                        toolResultContent = await tool.InvokeAsync(toolUseContent, cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception exception)
                    {
                        Serilog.Modify.Log(exception, "Harness: tool {ToolName} failed.", toolUseContent.Name);
                        toolResultContent = new ToolResultContent(toolUseContent.Id, string.Concat("The tool failed: ", exception.GetType().Name, "."), true);
                    }
                }

                string text = toolResultContent.Text ?? string.Empty;
                int characters = text.Length;
                bool truncated = characters > maxToolResultCharacters;
                if (truncated)
                {
                    text = string.Concat(text[..maxToolResultCharacters], "\n[Truncated: ", maxToolResultCharacters.ToString(CultureInfo.InvariantCulture), " of ", characters.ToString(CultureInfo.InvariantCulture), " characters shown. Narrow the request to see the rest.]");
                }

                ToolResultContent result = new(toolUseContent.Id, text, toolResultContent.IsError);

                double milliseconds_End = Milliseconds();
                await EmitAsync(new ToolCallCompletedEvent(toolUseContent.Id, toolUseContent.Name, result.IsError, milliseconds_End - milliseconds_Start, characters, truncated, milliseconds_End)).ConfigureAwait(false);

                return result;
            }

            static string? MissingProperties(ToolDefinition toolDefinition, JsonObject input)
            {
                if (Query.InputSchema(toolDefinition)?["required"] is not JsonArray jsonArray_Required)
                {
                    return null;
                }

                List<string> missing = [];
                foreach (JsonNode? jsonNode in jsonArray_Required)
                {
                    if (jsonNode is JsonValue jsonValue && jsonValue.TryGetValue(out string? name) && name is not null && (!input.TryGetPropertyValue(name, out JsonNode? jsonNode_Value) || jsonNode_Value is null))
                    {
                        missing.Add(name);
                    }
                }

                return missing.Count == 0 ? null : string.Join(", ", missing);
            }
        }
    }
}
