using DiGi.Harness.Classes;
using System;
using System.Security.Cryptography;
using System.Text;

namespace DiGi.Harness
{
    public static partial class Create
    {
        /// <summary>
        /// Seals the API key of a user's AI model with AES-256-GCM, bound to its account, connection and service (<see cref="Query.ModelKeyAssociatedData(string?, Guid, string?)"/>). The secret with the highest number is used, with a new random nonce each time.
        /// </summary>
        /// <param name="modelKeySecrets">The secrets of the web server.</param>
        /// <param name="key">The API key in the clear. It is not kept, logged or put into an error.</param>
        /// <param name="account">The account that owns the connection.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="service">The name of the service the key belongs to.</param>
        /// <returns>The sealed key, or null when there is no usable secret, no key, or the account, identifier or service cannot be bound.</returns>
        public static EncryptedModelKey? EncryptedModelKey(this ModelKeySecrets? modelKeySecrets, string? key, string? account, Guid id, string? service)
        {
            if (modelKeySecrets?.Secrets is null || modelKeySecrets.Secrets.Count == 0)
            {
                return null;
            }

            if (string.IsNullOrEmpty(key))
            {
                return null;
            }

            byte[]? bytes_AssociatedData = Query.ModelKeyAssociatedData(account, id, service);
            if (bytes_AssociatedData is null)
            {
                return null;
            }

            ModelKeySecret? modelKeySecret = null;
            foreach (ModelKeySecret? modelKeySecret_Temp in modelKeySecrets.Secrets)
            {
                if (modelKeySecret_Temp is not null && (modelKeySecret is null || modelKeySecret_Temp.Version > modelKeySecret.Version))
                {
                    modelKeySecret = modelKeySecret_Temp;
                }
            }

            if (modelKeySecret is null || string.IsNullOrEmpty(modelKeySecret.Secret))
            {
                return null;
            }

            byte[]? bytes_Secret = null;
            byte[] bytes_Key = Encoding.UTF8.GetBytes(key);
            try
            {
                bytes_Secret = System.Convert.FromBase64String(modelKeySecret.Secret);
                if (bytes_Secret.Length != Constants.ModelKey.SecretByteCount)
                {
                    return null;
                }

                byte[] bytes_Nonce = RandomNumberGenerator.GetBytes(Constants.ModelKey.NonceByteCount);
                byte[] bytes_Ciphertext = new byte[bytes_Key.Length];
                byte[] bytes_Tag = new byte[Constants.ModelKey.TagByteCount];

                using (AesGcm aesGcm = new(bytes_Secret, Constants.ModelKey.TagByteCount))
                {
                    aesGcm.Encrypt(bytes_Nonce, bytes_Key, bytes_Ciphertext, bytes_Tag, bytes_AssociatedData);
                }

                byte[] bytes_Encrypted = new byte[bytes_Ciphertext.Length + bytes_Tag.Length];
                bytes_Ciphertext.CopyTo(bytes_Encrypted, 0);
                bytes_Tag.CopyTo(bytes_Encrypted, bytes_Ciphertext.Length);

                return new EncryptedModelKey(System.Convert.ToBase64String(bytes_Encrypted), System.Convert.ToBase64String(bytes_Nonce), modelKeySecret.Version);
            }
            catch (FormatException)
            {
                return null;
            }
            finally
            {
                if (bytes_Secret is not null)
                {
                    CryptographicOperations.ZeroMemory(bytes_Secret);
                }

                CryptographicOperations.ZeroMemory(bytes_Key);
            }
        }
    }
}
