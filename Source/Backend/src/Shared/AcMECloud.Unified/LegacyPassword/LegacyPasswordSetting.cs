namespace AcMECloud.Unified.LegacyPassword
{
    /// <summary>
    /// Settings of the existing system's password encryption (section LegacyPassword). The existing system (admin_portal, the legacy
    /// admin_portal database) stores user_info.PASSWORD encrypted with SimpleEncrypt.dll: AES (Rijndael, 128-bit block) in CBC mode with PKCS7
    /// padding, a 32-byte ASCII key made of a salt padded with 'X', and a fixed 16-byte IV, written as Base64. Both values are secrets: they are
    /// supplied from user secrets or environment variables, never committed (the committed settings hold placeholders).
    /// </summary>
    public class LegacyPasswordSetting
    {
        /// <summary>Name of the configuration section.</summary>
        public const string SectionName = "LegacyPassword";

        /// <summary>Length of the encryption key in characters (a 256-bit key), as the existing system builds it.</summary>
        public const int KeyLength = 32;

        /// <summary>Length of the initialisation vector in bytes (one AES block).</summary>
        public const int InitVectorLength = 16;

        /// <summary>The character the existing system appends to the salt until the key is KeyLength characters long.</summary>
        public const char KeyPaddingCharacter = 'X';

        /// <summary>Gets or sets the salt the key is made of (the existing system's secret salt, as typed; it is not trimmed).</summary>
        public string Salt { get; set => field = value ?? string.Empty; } = string.Empty;

        /// <summary>Gets or sets the 16-byte initialisation vector, written as Base64.</summary>
        public string InitVector { get; set => field = value?.Trim() ?? string.Empty; } = string.Empty;
    }
}
