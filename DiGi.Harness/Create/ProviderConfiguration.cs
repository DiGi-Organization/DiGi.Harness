using DiGi.Harness.Classes;
using DiGi.Harness.Enums;
using System;
using System.Linq;

namespace DiGi.Harness
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the provider of one turn from a user's own connection: the service gives the protocol, the address and the request settings; the user gives the model and the key.
        /// <para>The result holds the key: keep it for the turn only, and never log or serialize it.</para>
        /// </summary>
        /// <param name="userProvider">The service of the connection, from <see cref="HarnessConfiguration.UserProviders"/>.</param>
        /// <param name="name">The name the conversation is bound to, which also appears in logs; it must not hold anything secret.</param>
        /// <param name="model">The model identifier at the service.</param>
        /// <param name="key">The user's key.</param>
        /// <returns>The provider, or null when the service is unknown or has no protocol, the address is not <c>https</c>, the name, model or key is blank, or the key holds a control character.</returns>
        public static ProviderConfiguration? ProviderConfiguration(this UserProvider? userProvider, string? name, string? model, string? key)
        {
            if (userProvider is null || userProvider.Protocol == Protocol.Undefined || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(key) || key.Any(char.IsControl))
            {
                return null;
            }

            // A user's key leaves the server only encrypted.
            if (!Uri.TryCreate(userProvider.BaseUri, UriKind.Absolute, out Uri? uri) || uri.Scheme != Uri.UriSchemeHttps)
            {
                return null;
            }

            // Thinking, effort and fallbacks stay off: a model that does not take one of them refuses the whole request.
            return new ProviderConfiguration(name, userProvider.DisplayName, userProvider.Protocol, userProvider.BaseUri, model, key, null, userProvider.MaxTokens, null, false, userProvider.ReplayReasoning, false, true, userProvider.SendMaxCompletionTokens);
        }
    }
}
