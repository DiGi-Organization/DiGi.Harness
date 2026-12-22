using DiGi.Harness.Classes;
using System;
using System.Security.Cryptography;
using System.Text;

namespace DiGi.Harness
{
    public static partial class Query
    {
        /// <summary>
        /// Opens a key sealed by <see cref="Create.EncryptedModelKey(ModelKeySecrets?, string?, string?, Guid, string?)"/> with the secret of the stored number.
        /// <para>It answers false, never an exception, for anything that does not open: an unknown secret number, a changed byte, another account, connection or service, or a value that is not Base64 or of the wrong size.</para>
        /// </summary>
        /// <param name="modelKeySecrets">The secrets of the web server.</param>
        /// <param name="encrypted">The ciphertext followed by its tag, as Base64.</param>
        /// <param name="nonce">The nonce, as Base64.</param>
        /// <param name="version">The number of the secret the key was sealed with.</param>
        /// <param name="account">The account that owns the connection.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="service">The name of the service the key belongs to.</param>
        /// <param name="key">The API key in the clear, or null when it did not open.</param>
        /// <returns>True when the key was opened; otherwise, false.</returns>
        public static bool TryDecryptModelKey(
            this ModelKeySecrets? modelKeySecrets,
            string? encrypted,
            string? nonce,
            int version,
            string? account,
            Guid id,
            string? service,
            out string? key)
        {
            key = null;

            byte[]? bytes_AssociatedData = ModelKeyAssociatedData(account, id, service);
            if (modelKeySecrets?.Secrets is null || bytes_AssociatedData is null || string.IsNullOrWhiteSpace(encrypted) || string.IsNullOrWhiteSpace(nonce))
            {
                return false;
            }

            string? secret = null;
            foreach (ModelKeySecret? modelKeySecret in modelKeySecrets.Secrets)
            {
                if (modelKeySecret?.Version == version)
                {
                    secret = modelKeySecret.Secret;
                    break;
                }
            }

            if (secret is null)
            {
                return false;
            }

            byte[]? bytes_Secret = null;
            byte[]? bytes_Key = null;
            try
            {
                bytes_Secret = System.Convert.FromBase64String(secret);
                byte[] bytes_Nonce = System.Convert.FromBase64String(nonce);
                byte[] bytes_Encrypted = System.Convert.FromBase64String(encrypted);
                if (bytes_Secret.Length != Constants.ModelKey.SecretByteCount || bytes_Nonce.Length != Constants.ModelKey.NonceByteCount || bytes_Encrypted.Length <= Constants.ModelKey.TagByteCount)
                {
                    return false;
                }

                int count = bytes_Encrypted.Length - Constants.ModelKey.TagByteCount;
                bytes_Key = new byte[count];

                using (AesGcm aesGcm = new(bytes_Secret, Constants.ModelKey.TagByteCount))
                {
                    aesGcm.Decrypt(bytes_Nonce, bytes_Encrypted.AsSpan(0, count), bytes_Encrypted.AsSpan(count), bytes_Key, bytes_AssociatedData);
                }

                key = Encoding.UTF8.GetString(bytes_Key);
                return true;
            }
            catch (Exception exception) when (exception is FormatException or CryptographicException)
            {
                return false;
            }
            finally
            {
                if (bytes_Secret is not null)
                {
                    CryptographicOperations.ZeroMemory(bytes_Secret);
                }

                if (bytes_Key is not null)
                {
                    CryptographicOperations.ZeroMemory(bytes_Key);
                }
            }
        }
    }
}
