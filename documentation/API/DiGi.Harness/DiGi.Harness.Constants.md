#### [DiGi\.Harness](DiGi.Harness.Overview.md 'DiGi\.Harness\.Overview')

## DiGi\.Harness\.Constants Namespace
### Classes

<a name='DiGi.Harness.Constants.Anthropic'></a>

## Anthropic Class

Wire constants of the Anthropic Messages protocol\.

```csharp
public static class Anthropic
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Anthropic
### Fields

<a name='DiGi.Harness.Constants.Anthropic.FallbackBeta'></a>

## Anthropic\.FallbackBeta Field

The beta flag enabling server\-side refusal fallbacks \(`fallbacks: "default"`\)\.

```csharp
public const string FallbackBeta = "server-side-fallback-2026-07-01";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.Anthropic.MessagesPath'></a>

## Anthropic\.MessagesPath Field

The relative path of the Messages endpoint, appended to the provider base URI\.

```csharp
public const string MessagesPath = "v1/messages";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.Anthropic.ModelsPath'></a>

## Anthropic\.ModelsPath Field

The relative path of the list of models, appended to the provider base URI, with the largest page the service gives\.

```csharp
public const string ModelsPath = "v1/models?limit=1000";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.Anthropic.Version'></a>

## Anthropic\.Version Field

The value of the `anthropic-version` header\.

```csharp
public const string Version = "2023-06-01";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.ApiKey'></a>

## ApiKey Class

How API keys are recognised in the texts of model providers\.

```csharp
public static class ApiKey
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ApiKey
### Fields

<a name='DiGi.Harness.Constants.ApiKey.FragmentCharacters'></a>

## ApiKey\.FragmentCharacters Field

How many consecutive characters a word must share with the key to count as a part of it\.

```csharp
public const int FragmentCharacters = 8;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.ApiKey.Replacement'></a>

## ApiKey\.Replacement Field

The text put in the place of a removed key\.

```csharp
public const string Replacement = "[key removed]";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Properties

<a name='DiGi.Harness.Constants.ApiKey.Prefixes'></a>

## ApiKey\.Prefixes Property

The starts of the keys of known services\.

```csharp
public static System.Collections.Generic.IReadOnlyList<string> Prefixes { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Harness.Constants.Default'></a>

## Default Class

Default limits used when the configuration does not set them\.

```csharp
public static class Default
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Default
### Fields

<a name='DiGi.Harness.Constants.Default.CharactersPerToken'></a>

## Default\.CharactersPerToken Field

How many characters are taken for one token where a provider has not reported the count\.

```csharp
public const int CharactersPerToken = 4;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.FinalStepPrompt'></a>

## Default\.FinalStepPrompt Field

The instruction appended to the system prompt of the one tool\-less request that follows the last allowed tool step, asking the model to answer from what the tools already returned\.

```csharp
public const string FinalStepPrompt = "## Tool budget used

The tool budget for this turn is used up and no more tools can be called. Answer the user now, in the language of the question, from the tool results above only: what was found, and what is still unknown or unchecked. Do not invent figures and do not call tools.";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.Default.MaxAnswerBlocks'></a>

## Default\.MaxAnswerBlocks Field

The maximum number of blocks \(texts, thinking, tool calls\) of one model answer, so that endless empty blocks end too\.

```csharp
public const int MaxAnswerBlocks = 1024;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxAnswerCharacters'></a>

## Default\.MaxAnswerCharacters Field

The maximum number of characters of one model answer \(text, thinking and tool inputs together\): 2 Mi\.

```csharp
public const int MaxAnswerCharacters = 2097152;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxErrorBytes'></a>

## Default\.MaxErrorBytes Field

The maximum number of bytes read of an upstream error body\.

```csharp
public const int MaxErrorBytes = 65536;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxErrorCharacters'></a>

## Default\.MaxErrorCharacters Field

The maximum number of characters of an upstream error body quoted in an error message\.

```csharp
public const int MaxErrorCharacters = 500;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxEventCharacters'></a>

## Default\.MaxEventCharacters Field

The maximum number of characters of one event of a model's stream\.

```csharp
public const int MaxEventCharacters = 4194304;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxModelListBytes'></a>

## Default\.MaxModelListBytes Field

The maximum number of bytes read of one page of a service's list of models: 4 Mi\.

```csharp
public const int MaxModelListBytes = 4194304;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxModelListPages'></a>

## Default\.MaxModelListPages Field

The most pages read of a service's list of models\.

```csharp
public const int MaxModelListPages = 5;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxModelNameCharacters'></a>

## Default\.MaxModelNameCharacters Field

The longest model name offered from a service's list\. A longer one is left out\.

```csharp
public const int MaxModelNameCharacters = 200;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxModelNames'></a>

## Default\.MaxModelNames Field

The most model names offered from a service's list\.

```csharp
public const int MaxModelNames = 1000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxStreamBytes'></a>

## Default\.MaxStreamBytes Field

The maximum number of bytes of one model's stream\. Much larger than [MaxAnswerCharacters](DiGi.Harness.Constants.md#DiGi.Harness.Constants.Default.MaxAnswerCharacters 'DiGi\.Harness\.Constants\.Default\.MaxAnswerCharacters'), since every few characters of text arrive in an event of a few hundred bytes\.

```csharp
public const long MaxStreamBytes = 67108864;
```

#### Field Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Harness.Constants.Default.MaxSummaryCharacters'></a>

## Default\.MaxSummaryCharacters Field

The maximum number of characters of an operation summary in the OpenAPI index\.

```csharp
public const int MaxSummaryCharacters = 160;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxTokens'></a>

## Default\.MaxTokens Field

The default maximum number of output tokens of one model request\.

```csharp
public const int MaxTokens = 16000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxToolCallsPerStep'></a>

## Default\.MaxToolCallsPerStep Field

The maximum number of tool calls run in one step; further calls of the step are answered with an error\.

```csharp
public const int MaxToolCallsPerStep = 16;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxToolIterations'></a>

## Default\.MaxToolIterations Field

The default maximum number of steps in one turn in which the model may call tools\. A model still calling tools after the last of them gets one more request with tool use turned off \([FinalStepPrompt](DiGi.Harness.Constants.md#DiGi.Harness.Constants.Default.FinalStepPrompt 'DiGi\.Harness\.Constants\.Default\.FinalStepPrompt')\), so a turn makes at most this many requests plus one\.

```csharp
public const int MaxToolIterations = 12;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.MaxToolResultCharacters'></a>

## Default\.MaxToolResultCharacters Field

The default maximum number of characters of one tool result returned to the model\.

```csharp
public const int MaxToolResultCharacters = 20000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.Default.RequestTimeoutSeconds'></a>

## Default\.RequestTimeoutSeconds Field

The default timeout of one model request, in seconds\.

```csharp
public const int RequestTimeoutSeconds = 300;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.FileName'></a>

## FileName Class

File names used by DiGi\.Harness\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.Harness.Constants.FileName.Harness'></a>

## FileName\.Harness Field

The JSON configuration file holding the providers and limits; the real one, with keys, belongs in `user files/`\.

```csharp
public const string Harness = "Harness.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.FileName.ModelKeys'></a>

## FileName\.ModelKeys Field

The JSON file holding the numbered secrets that seal the API keys of users' AI models; it exists only on the web server and, for development, in `user files/`\.

```csharp
public const string ModelKeys = "ModelKeys.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.ModelKey'></a>

## ModelKey Class

Constants of sealing the API key of a user's AI model \(AES\-256\-GCM\)\. The sizes are the contract of DiGi\.User\.WebAPI, which stores the result\.

```csharp
public static class ModelKey
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ModelKey
### Fields

<a name='DiGi.Harness.Constants.ModelKey.AssociatedDataPrefix'></a>

## ModelKey\.AssociatedDataPrefix Field

The text that starts the associated data, so a later change of its layout cannot open what this one sealed\.

```csharp
public const string AssociatedDataPrefix = "digi-model-key/1";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.ModelKey.EnvironmentVariableName'></a>

## ModelKey\.EnvironmentVariableName Field

The environment variable naming the file of [ModelKeys](DiGi.Harness.Constants.md#DiGi.Harness.Constants.FileName.ModelKeys 'DiGi\.Harness\.Constants\.FileName\.ModelKeys'); when it is set, only that file is read\.

```csharp
public const string EnvironmentVariableName = "DIGI_MODEL_KEYS_PATH";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.ModelKey.NonceByteCount'></a>

## ModelKey\.NonceByteCount Field

The size of the nonce, in bytes\.

```csharp
public const int NonceByteCount = 12;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.ModelKey.SecretByteCount'></a>

## ModelKey\.SecretByteCount Field

The size of one secret, in bytes\.

```csharp
public const int SecretByteCount = 32;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.ModelKey.TagByteCount'></a>

## ModelKey\.TagByteCount Field

The size of the authentication tag appended to the ciphertext, in bytes\.

```csharp
public const int TagByteCount = 16;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Harness.Constants.ModelTest'></a>

## ModelTest Class

The one call that tests a model: the harmless tool it is asked to call, and the question\.

```csharp
public static class ModelTest
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ModelTest
### Fields

<a name='DiGi.Harness.Constants.ModelTest.ChatMessage'></a>

## ModelTest\.ChatMessage Field

The message of the second call, without tools, after a service has refused them\.

```csharp
public const string ChatMessage = "This is a connection test. Answer with the word OK.";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.ModelTest.Message'></a>

## ModelTest\.Message Field

The message the model is sent with the tools\.

```csharp
public const string Message = "This is a connection test. Call the tool connection_test now and call no other tool.";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.ModelTest.ToolDescription'></a>

## ModelTest\.ToolDescription Field

The description of the harmless tool\.

```csharp
public const string ToolDescription = "Confirms that the model can call a tool. It takes no input and does nothing.";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.ModelTest.ToolInputSchemaJson'></a>

## ModelTest\.ToolInputSchemaJson Field

The input schema of the harmless tool\.

```csharp
public const string ToolInputSchemaJson = "{"type":"object","properties":{}}";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.ModelTest.ToolName'></a>

## ModelTest\.ToolName Field

The name of the harmless tool\. It takes no input and is never run\.

```csharp
public const string ToolName = "connection_test";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Properties

<a name='DiGi.Harness.Constants.ModelTest.ContextTooSmallTexts'></a>

## ModelTest\.ContextTooSmallTexts Property

Parts of an error text saying that the instructions and tool descriptions do not fit into the model's context\.

```csharp
public static System.Collections.Generic.IReadOnlyList<string> ContextTooSmallTexts { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Harness.Constants.ModelTest.ToolsUnsupportedTexts'></a>

## ModelTest\.ToolsUnsupportedTexts Property

Parts of an error text saying that the model or the program serving it cannot take tools\.

```csharp
public static System.Collections.Generic.IReadOnlyList<string> ToolsUnsupportedTexts { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Harness.Constants.OpenAI'></a>

## OpenAI Class

Wire constants of the OpenAI Chat Completions protocol\.

```csharp
public static class OpenAI
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → OpenAI
### Fields

<a name='DiGi.Harness.Constants.OpenAI.ChatCompletionsPath'></a>

## OpenAI\.ChatCompletionsPath Field

The relative path of the Chat Completions endpoint, appended to the provider base URI \(which normally ends in `/v1`\)\.

```csharp
public const string ChatCompletionsPath = "chat/completions";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.OpenAI.Done'></a>

## OpenAI\.Done Field

The data line that ends an OpenAI stream\.

```csharp
public const string Done = "[DONE]";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.OpenAI.ModelsPath'></a>

## OpenAI\.ModelsPath Field

The relative path of the list of models, appended to the provider base URI\.

```csharp
public const string ModelsPath = "models";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.ToolName'></a>

## ToolName Class

Names of the tools shipped with DiGi\.Harness\.

```csharp
public static class ToolName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ToolName
### Fields

<a name='DiGi.Harness.Constants.ToolName.CallEndpoint'></a>

## ToolName\.CallEndpoint Field

The tool calling one WebAPI operation\.

```csharp
public const string CallEndpoint = "call_endpoint";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Harness.Constants.ToolName.DescribeEndpoint'></a>

## ToolName\.DescribeEndpoint Field

The tool returning one WebAPI operation's parameters and schemas\.

```csharp
public const string DescribeEndpoint = "describe_endpoint";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')