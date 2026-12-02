namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Hand-written ILegacyPasswordCipher that wraps the value as "enc(value)", so a test can see single and double encryption.
    /// </summary>
    public sealed class FakePasswordCipher: ILegacyPasswordCipher
    {
        /// <summary>
        /// Wraps the value as "enc(value)".
        /// </summary>
        /// <param name="plainText">The value.</param>
        /// <returns>The wrapped value.</returns>
        public string Encrypt(string plainText)
        {
            return "enc(" + plainText + ")";
        }
    }
}
