using System.Collections.Generic;

namespace DiGi.Harness.Constants
{
    /// <summary>
    /// File names used by DiGi.Harness.
    /// </summary>
    public static class FileName
    {
        /// <summary>
        /// The JSON configuration file holding the providers and limits; the real one, with keys, belongs in <c>user files/</c>.
        /// </summary>
        public const string Harness = "Harness.json";

        /// <summary>
        /// The JSON file holding the numbered secrets that seal the API keys of users' AI models; it exists only on the web server and, for development, in <c>user files/</c>.
        /// </summary>
        public const string ModelKeys = "ModelKeys.json";
    }

    /// <summary>
    /// Constants of sealing the API key of a user's AI model (AES-256-GCM). The sizes are the contract of DiGi.User.WebAPI, which stores the result.
    /// </summary>
    public static class ModelKey
    {
        /// <summary>
        /// The text that starts the associated data, so a later change of its layout cannot open what this one sealed.
        /// </summary>
        public const string AssociatedDataPrefix = "digi-model-key/1";

        /// <summary>
        /// The environment variable naming the file of <see cref="FileName.ModelKeys"/>; when it is set, only that file is read.
        /// </summary>
        public const string EnvironmentVariableName = "DIGI_MODEL_KEYS_PATH";

        /// <summary>
        /// The size of the nonce, in bytes.
        /// </summary>
        public const int NonceByteCount = 12;

        /// <summary>
        /// The size of one secret, in bytes.
        /// </summary>
        public const int SecretByteCount = 32;

        /// <summary>
        /// The size of the authentication tag appended to the ciphertext, in bytes.
        /// </summary>
        public const int TagByteCount = 16;
    }

    /// <summary>
    /// Wire constants of the Anthropic Messages protocol.
    /// </summary>
    public static class Anthropic
    {
        /// <summary>
        /// The relative path of the Messages endpoint, appended to the provider base URI.
        /// </summary>
        public const string MessagesPath = "v1/messages";

        /// <summary>
        /// The relative path of the list of models, appended to the provider base URI, with the largest page the service gives.
        /// </summary>
        public const string ModelsPath = "v1/models?limit=1000";

        /// <summary>
        /// The value of the <c>anthropic-version</c> header.
        /// </summary>
        public const string Version = "2023-06-01";

        /// <summary>
        /// The beta flag enabling server-side refusal fallbacks (<c>fallbacks: "default"</c>).
        /// </summary>
        public const string FallbackBeta = "server-side-fallback-2026-07-01";
    }

    /// <summary>
    /// Wire constants of the OpenAI Chat Completions protocol.
    /// </summary>
    public static class OpenAI
    {
        /// <summary>
        /// The relative path of the Chat Completions endpoint, appended to the provider base URI (which normally ends in <c>/v1</c>).
        /// </summary>
        public const string ChatCompletionsPath = "chat/completions";

        /// <summary>
        /// The relative path of the list of models, appended to the provider base URI.
        /// </summary>
        public const string ModelsPath = "models";

        /// <summary>
        /// The data line that ends an OpenAI stream.
        /// </summary>
        public const string Done = "[DONE]";
    }

    /// <summary>
    /// Names of the tools shipped with DiGi.Harness.
    /// </summary>
    public static class ToolName
    {
        /// <summary>
        /// The tool returning one WebAPI operation's parameters and schemas.
        /// </summary>
        public const string DescribeEndpoint = "describe_endpoint";

        /// <summary>
        /// The tool calling one WebAPI operation.
        /// </summary>
        public const string CallEndpoint = "call_endpoint";
    }

    /// <summary>
    /// The one call that tests a model: the harmless tool it is asked to call, and the question.
    /// </summary>
    public static class ModelTest
    {
        /// <summary>
        /// The name of the harmless tool. It takes no input and is never run.
        /// </summary>
        public const string ToolName = "connection_test";

        /// <summary>
        /// The description of the harmless tool.
        /// </summary>
        public const string ToolDescription = "Confirms that the model can call a tool. It takes no input and does nothing.";

        /// <summary>
        /// The input schema of the harmless tool.
        /// </summary>
        public const string ToolInputSchemaJson = "{\"type\":\"object\",\"properties\":{}}";

        /// <summary>
        /// The message the model is sent with the tools.
        /// </summary>
        public const string Message = "This is a connection test. Call the tool connection_test now and call no other tool.";

        /// <summary>
        /// The message of the second call, without tools, after a service has refused them.
        /// </summary>
        public const string ChatMessage = "This is a connection test. Answer with the word OK.";

        /// <summary>
        /// Parts of an error text saying that the instructions and tool descriptions do not fit into the model's context.
        /// </summary>
        public static IReadOnlyList<string> ContextTooSmallTexts { get; } = ["context length", "context_length", "context window", "maximum context", "exceeds the context", "exceeds the available context", "context size", "n_ctx", "prompt is too long", "input is too long", "input token count", "too many tokens"];

        /// <summary>
        /// Parts of an error text saying that the model or the program serving it cannot take tools.
        /// </summary>
        public static IReadOnlyList<string> ToolsUnsupportedTexts { get; } = ["does not support tools", "does not support tool", "support tool use", "tools is not supported", "tools are not supported", "tool use is not supported", "function calling is not", "does not support function"];
    }

    /// <summary>
    /// How API keys are recognised in the texts of model providers.
    /// </summary>
    public static class ApiKey
    {
        /// <summary>
        /// The text put in the place of a removed key.
        /// </summary>
        public const string Replacement = "[key removed]";

        /// <summary>
        /// How many consecutive characters a word must share with the key to count as a part of it.
        /// </summary>
        public const int FragmentCharacters = 8;

        /// <summary>
        /// The starts of the keys of known services.
        /// </summary>
        public static IReadOnlyList<string> Prefixes { get; } = ["sk-", "sk_", "AIza", "gsk_", "xai-", "digi_pat_"];
    }

    /// <summary>
    /// Default limits used when the configuration does not set them.
    /// </summary>
    public static class Default
    {
        /// <summary>
        /// The default maximum number of steps in one turn in which the model may call tools. A model still calling tools after the last of them gets one more request with tool use turned off (<see cref="FinalStepPrompt"/>), so a turn makes at most this many requests plus one.
        /// </summary>
        public const int MaxToolIterations = 12;

        /// <summary>
        /// The instruction appended to the system prompt of the one tool-less request that follows the last allowed tool step, asking the model to answer from what the tools already returned.
        /// </summary>
        public const string FinalStepPrompt = "## Tool budget used\n\nThe tool budget for this turn is used up and no more tools can be called. Answer the user now, in the language of the question, from the tool results above only: what was found, and what is still unknown or unchecked. Do not invent figures and do not call tools.";

        /// <summary>
        /// The default maximum number of characters of one tool result returned to the model.
        /// </summary>
        public const int MaxToolResultCharacters = 20000;

        /// <summary>
        /// The maximum number of tool calls run in one step; further calls of the step are answered with an error.
        /// </summary>
        public const int MaxToolCallsPerStep = 16;

        /// <summary>
        /// The maximum number of characters of one model answer (text, thinking and tool inputs together): 2 Mi.
        /// </summary>
        public const int MaxAnswerCharacters = 2 * 1024 * 1024;

        /// <summary>
        /// The maximum number of blocks (texts, thinking, tool calls) of one model answer, so that endless empty blocks end too.
        /// </summary>
        public const int MaxAnswerBlocks = 1024;

        /// <summary>
        /// The maximum number of characters of one event of a model's stream.
        /// </summary>
        public const int MaxEventCharacters = 4 * 1024 * 1024;

        /// <summary>
        /// The maximum number of bytes of one model's stream. Much larger than <see cref="MaxAnswerCharacters"/>, since every few characters of text arrive in an event of a few hundred bytes.
        /// </summary>
        public const long MaxStreamBytes = 64 * 1024 * 1024;

        /// <summary>
        /// The maximum number of bytes read of an upstream error body.
        /// </summary>
        public const int MaxErrorBytes = 64 * 1024;

        /// <summary>
        /// The default maximum number of output tokens of one model request.
        /// </summary>
        public const int MaxTokens = 16000;

        /// <summary>
        /// How many characters are taken for one token where a provider has not reported the count.
        /// </summary>
        public const int CharactersPerToken = 4;

        /// <summary>
        /// The default timeout of one model request, in seconds.
        /// </summary>
        public const int RequestTimeoutSeconds = 300;

        /// <summary>
        /// The maximum number of characters of an upstream error body quoted in an error message.
        /// </summary>
        public const int MaxErrorCharacters = 500;

        /// <summary>
        /// The maximum number of characters of an operation summary in the OpenAPI index.
        /// </summary>
        public const int MaxSummaryCharacters = 160;

        /// <summary>
        /// The longest model name offered from a service's list. A longer one is left out.
        /// </summary>
        public const int MaxModelNameCharacters = 200;

        /// <summary>
        /// The most model names offered from a service's list.
        /// </summary>
        public const int MaxModelNames = 1000;

        /// <summary>
        /// The maximum number of bytes read of one page of a service's list of models: 4 Mi.
        /// </summary>
        public const int MaxModelListBytes = 4 * 1024 * 1024;

        /// <summary>
        /// The most pages read of a service's list of models.
        /// </summary>
        public const int MaxModelListPages = 5;
    }
}
