using DiGi.Harness.Classes;
using DiGi.Harness.Enums;
using DiGi.Harness.Interfaces;
using System;
using System.Collections.Generic;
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
        /// Tests a model with one call that carries the assistant's real instructions and tool descriptions and one harmless tool to call, so it also finds a model whose context is too small. No tool is run.
        /// <para>A service that refuses the call because of the tools gets one more call without them, to tell a chat-only model from one that does not answer.</para>
        /// </summary>
        /// <param name="httpClient">The client; it must not follow redirects.</param>
        /// <param name="providerConfiguration">The provider of the model.</param>
        /// <param name="systemPrompt">The assistant's instructions.</param>
        /// <param name="toolDefinitions">The descriptions of the assistant's tools.</param>
        /// <param name="cancellationToken">The token that cancels the test; the caller limits its time with it.</param>
        /// <returns>What the test found.</returns>
        public static async Task<ModelTestResult> TestModelAsync(this HttpClient? httpClient, ProviderConfiguration? providerConfiguration, string? systemPrompt, IEnumerable<ToolDefinition>? toolDefinitions, CancellationToken cancellationToken = default)
        {
            if (httpClient is null || providerConfiguration is null || !Query.IsUsable(providerConfiguration))
            {
                return new ModelTestResult(ModelTestOutcome.Undefined, ErrorCategory.InvalidConfiguration, "The HTTP client or provider is missing, or the provider is not usable.");
            }

            List<ToolDefinition> toolDefinitions_Test = [new ToolDefinition(Constants.ModelTest.ToolName, Constants.ModelTest.ToolDescription, Constants.ModelTest.ToolInputSchemaJson)];
            HashSet<string> names = new(StringComparer.Ordinal) { Constants.ModelTest.ToolName };
            foreach (ToolDefinition toolDefinition in toolDefinitions ?? [])
            {
                if (toolDefinition?.Name is string name && names.Add(name))
                {
                    toolDefinitions_Test.Add(toolDefinition);
                }
            }

            CompletionResult completionResult = await CallAsync(toolDefinitions_Test).ConfigureAwait(false);

            bool toolsRefused = false;
            if (completionResult.ErrorCategory is not (ErrorCategory.Undefined or ErrorCategory.KeyRefused or ErrorCategory.LimitReached or ErrorCategory.TooManyRequests) && Contains(completionResult.ErrorMessage, Constants.ModelTest.ToolsUnsupportedTexts))
            {
                toolsRefused = true;
                completionResult = await CallAsync([]).ConfigureAwait(false);
            }

            ModelTestOutcome modelTestOutcome;
            if (completionResult.ErrorCategory != ErrorCategory.Undefined)
            {
                modelTestOutcome = completionResult.ErrorCategory switch
                {
                    ErrorCategory.KeyRefused => ModelTestOutcome.KeyRefused,
                    ErrorCategory.InvalidConfiguration => ModelTestOutcome.Undefined,
                    // The service asks to wait or the account is out of credit: this says nothing about the model.
                    ErrorCategory.LimitReached or ErrorCategory.TooManyRequests => ModelTestOutcome.Undefined,
                    _ when Contains(completionResult.ErrorMessage, Constants.ModelTest.ContextTooSmallTexts) => ModelTestOutcome.ContextTooSmall,
                    _ => ModelTestOutcome.NoAnswer,
                };
            }
            else
            {
                List<IContent> contents = completionResult.Message?.Contents?.ToList() ?? [];
                List<ToolUseContent> toolUseContents = contents.OfType<ToolUseContent>().ToList();

                if (completionResult.StopReason == StopReason.Refusal || contents.Count == 0)
                {
                    modelTestOutcome = ModelTestOutcome.NoAnswer;
                }
                else if (!toolsRefused && toolUseContents.Exists(x => x.Name is not null && names.Contains(x.Name) && Query.Input(x) is not null))
                {
                    modelTestOutcome = ModelTestOutcome.Works;
                }
                else
                {
                    modelTestOutcome = ModelTestOutcome.ChatOnly;
                }
            }

            Serilog.Modify.Log("Harness: test of a model (Provider={Provider}, Model={Model}) found {ModelTestOutcome}.", providerConfiguration.Name ?? string.Empty, providerConfiguration.Model ?? string.Empty, modelTestOutcome);

            return new ModelTestResult(modelTestOutcome, completionResult.ErrorCategory, completionResult.ErrorMessage);

            async Task<CompletionResult> CallAsync(List<ToolDefinition> toolDefinitions_Call)
            {
                Conversation conversation = new(providerConfiguration.Name, [new Message(Role.User, [new TextContent(toolDefinitions_Call.Count == 0 ? Constants.ModelTest.ChatMessage : Constants.ModelTest.Message)])]);

                JsonObject? body = providerConfiguration.Protocol == Protocol.Anthropic
                    ? conversation.ToAnthropic_JsonObject(providerConfiguration, toolDefinitions_Call, systemPrompt, ToolChoice.Auto)
                    : conversation.ToOpenAI_JsonObject(providerConfiguration, toolDefinitions_Call, systemPrompt, ToolChoice.Auto);

                return await httpClient.CompleteAsync(providerConfiguration, body, null, null, cancellationToken: cancellationToken).ConfigureAwait(false);
            }

            static bool Contains(string? text, IReadOnlyList<string> values)
            {
                return text is not null && values.Any(x => text.Contains(x, StringComparison.OrdinalIgnoreCase));
            }
        }
    }
}
