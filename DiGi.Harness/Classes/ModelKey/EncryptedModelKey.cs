namespace DiGi.Harness.Classes
{
    /// <summary>
    /// A user's API key after it has been sealed for storage.
    /// <para>The key is never stored or sent in the clear: <see cref="Encrypted"/> carries the AES-256-GCM ciphertext with its 16-byte tag appended, both as Base64, and <see cref="Nonce"/> carries the 12-byte nonce as Base64. <see cref="Version"/> names the secret that sealed the key, so bytes sealed with a rotated secret can be told apart from those sealed with the current one.</para>
    /// </summary>
    public class EncryptedModelKey
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EncryptedModelKey"/> class.
        /// </summary>
        /// <param name="encrypted">The AES-256-GCM ciphertext of the key, followed by its 16-byte tag, as Base64.</param>
        /// <param name="nonce">The 12-byte nonce the ciphertext was sealed with, as Base64.</param>
        /// <param name="version">The number of the secret that sealed the key.</param>
        public EncryptedModelKey(string encrypted, string nonce, int version)
        {
            Encrypted = encrypted;
            Nonce = nonce;
            Version = version;
        }

        /// <summary>
        /// Gets the AES-256-GCM ciphertext of the key, followed by its 16-byte tag, as Base64.
        /// </summary>
        public string Encrypted { get; }

        /// <summary>
        /// Gets the 12-byte nonce the ciphertext was sealed with, as Base64.
        /// </summary>
        public string Nonce { get; }

        /// <summary>
        /// Gets the number of the secret that sealed the key.
        /// </summary>
        public int Version { get; }
    }
}
