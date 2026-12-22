using System;
using System.Globalization;
using System.Text;

namespace DiGi.Harness
{
    public static partial class Query
    {
        /// <summary>
        /// The associated data of AES-GCM that binds a sealed key to its account, connection and service, so a copy in another row does not open: the UTF-8 bytes of <see cref="Constants.ModelKey.AssociatedDataPrefix"/>, the account, the connection identifier in the "D" format and the service, each on its own line.
        /// </summary>
        /// <param name="account">The account that owns the connection: the email of the session, as the service answers it. Compared exactly.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="service">The name of the service the key belongs to, exactly as it is stored.</param>
        /// <returns>The bytes, or null when a part is missing, blank or holds a control character, or the identifier is empty.</returns>
        public static byte[]? ModelKeyAssociatedData(string? account, Guid id, string? service)
        {
            if (string.IsNullOrWhiteSpace(account))
            {
                return null;
            }

            foreach (char character in account)
            {
                if (char.IsControl(character))
                {
                    return null;
                }
            }

            if (id == Guid.Empty)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(service))
            {
                return null;
            }

            foreach (char character in service)
            {
                if (char.IsControl(character))
                {
                    return null;
                }
            }

            string associatedData = string.Join("\n", Constants.ModelKey.AssociatedDataPrefix, account, id.ToString("D", CultureInfo.InvariantCulture), service);

            return Encoding.UTF8.GetBytes(associatedData);
        }
    }
}
