namespace AcMECloud.Unified.LegacyPassword
{
    /// <summary>
    /// The existing system's password encryption (SimpleEncrypt.dll, SimpleEncDec.EncryptString), reproduced with the .NET AES class: same key,
    /// IV, mode, padding and text encoding, so the result is byte for byte what the existing system stores. Verified against SimpleEncrypt.dll on
    /// 2026-11-26 (Doc/Migration/Admin/01-SignIn).
    /// </summary>
    /// <param name="options">The LegacyPassword settings (salt and IV), supplied from user secrets or the environment.</param>
    public sealed class LegacyPasswordCipher(IOptions<LegacyPasswordSetting> options): ILegacyPasswordCipher
    {
        /// <summary>
        /// Encrypts a value as the existing system does.
        /// </summary>
        /// <remarks>
        /// Purpose: Produce the value the existing system stores in user_info.PASSWORD for this password.
        /// Business Logic: As SimpleEncDec.EncryptString: an empty value gives an empty string; the value is cut at its first NUL character
        /// (StripNullCharacters); the key is the salt cut or padded with 'X' to 32 characters, read as ASCII; the IV is the configured 16 bytes;
        /// the value is read as ASCII (a non-ASCII character becomes '?', as in the existing system), encrypted with AES-CBC and PKCS7 padding,
        /// and written as Base64.
        /// Response Details: The Base64 text.
        /// </remarks>
        /// <param name="plainText">The value to encrypt.</param>
        /// <returns>The encrypted value as Base64, or an empty string for an empty value.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="plainText"/> is null.</exception>
        /// <exception cref="InvalidOperationException">LegacyPassword:Salt or LegacyPassword:InitVector is not configured, or the IV is not the Base64 of 16 bytes.</exception>
        public string Encrypt(string plainText)
        {
            ArgumentNullException.ThrowIfNull(plainText);
            if (plainText.Length == 0)
            {
                return string.Empty;
            }

            var setting = options.Value;
            if (string.IsNullOrEmpty(setting.Salt) || string.IsNullOrEmpty(setting.InitVector))
            {
                throw new InvalidOperationException(ExceptionMessages.LegacyPasswordSettingMissing);
            }

            byte[] initVector = new byte[LegacyPasswordSetting.InitVectorLength];
            if (!Convert.TryFromBase64String(setting.InitVector, initVector, out int ivLength) || ivLength != LegacyPasswordSetting.InitVectorLength)
            {
                throw new InvalidOperationException(ExceptionMessages.LegacyPasswordSettingMissing);
            }

            string key = setting.Salt.Length >= LegacyPasswordSetting.KeyLength ? setting.Salt[..LegacyPasswordSetting.KeyLength] : setting.Salt.PadRight(LegacyPasswordSetting.KeyLength, LegacyPasswordSetting.KeyPaddingCharacter);
            int nullIndex = plainText.IndexOf('\0', StringComparison.Ordinal);
            string value = nullIndex >= 0 ? plainText[..nullIndex] : plainText;

            using var aes = Aes.Create();
            aes.Key = Encoding.ASCII.GetBytes(key);
            return Convert.ToBase64String(aes.EncryptCbc(Encoding.ASCII.GetBytes(value), initVector, PaddingMode.PKCS7));
        }
    }
}
