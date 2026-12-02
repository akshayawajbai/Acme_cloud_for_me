namespace AcMECloud.Unified.LegacyPassword
{
    /// <summary>
    /// Encrypts a password the way the existing system does (SimpleEncrypt.dll, CommonMember.EncryptValue), so a password can be compared with,
    /// and written to, user_info.PASSWORD of the existing databases. The existing system compares encrypted values; it never decrypts to sign in.
    /// </summary>
    public interface ILegacyPasswordCipher
    {
        /// <summary>
        /// Encrypts a value as the existing system does.
        /// </summary>
        /// <remarks>
        /// Purpose: Produce the value the existing system stores in user_info.PASSWORD for this password.
        /// Business Logic: An empty value gives an empty string; the value is cut at its first NUL character; it is read as ASCII; the result is
        /// AES-CBC with PKCS7 padding under the configured key and IV, written as Base64.
        /// Response Details: The Base64 text, the same bytes the existing system produces for the same input.
        /// </remarks>
        /// <param name="plainText">The value to encrypt (a password as typed, or an encrypted value when the existing system encrypts twice).</param>
        /// <returns>The encrypted value as Base64, or an empty string for an empty value.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="plainText"/> is null.</exception>
        /// <exception cref="InvalidOperationException">LegacyPassword:Salt or LegacyPassword:InitVector is not configured, or the IV is not the Base64 of 16 bytes.</exception>
        string Encrypt(string plainText);
    }
}
