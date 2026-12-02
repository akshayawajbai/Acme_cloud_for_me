namespace AcMECloud.Unified.Tests.LegacyPassword
{
    /// <summary>
    /// Tests for <see cref="LegacyPasswordCipher"/>: the existing system's password encryption (salt padded with 'X' to a 32-character key,
    /// fixed IV, AES-CBC with PKCS7, Base64). The values were computed independently with the .NET Aes class under a TEST salt and IV; the real
    /// salt and IV are secrets and never appear in a test.
    /// </summary>
    public class LegacyPasswordCipherTests
    {
        private const string TestSalt = "TestSalt#123";
        private const string TestInitVector = "AAECAwQFBgcICQoLDA0ODw==";

        /// <summary>
        /// Creates the cipher over the given settings.
        /// </summary>
        private static LegacyPasswordCipher Create(string salt = TestSalt, string initVector = TestInitVector)
        {
            return new LegacyPasswordCipher(Options.Create(new LegacyPasswordSetting { Salt = salt, InitVector = initVector }));
        }

        [Theory]
        [InlineData("Test@123", "eJTcfLoU+G5dtwNLHjkriQ==")]
        [InlineData("Abcdefghijklmnop", "QUO/0zJOtlNT8slYJHPuN+rt0pMN5PcKTx5Ba3W70mg=")]
        [InlineData("a", "JkAAyJbc1uyRBaUTsbYZUw==")]
        public void Encrypt_Value_GivesTheKnownCipherText(string plainText, string expected)
        {
            Assert.Equal(expected, Create().Encrypt(plainText));
        }

        [Fact]
        public void Encrypt_SaltLongerThanTheKey_IsCutTo32Characters()
        {
            Assert.Equal("CkiR2X0hn3zfGKBLZD54Zg==", Create("0123456789abcdefghijklmnopqrstuvwxyzABCDEFG").Encrypt("Test@123"));
        }

        [Fact]
        public void Encrypt_SameValueTwice_GivesTheSameText()
        {
            var cipher = Create();

            Assert.Equal(cipher.Encrypt("Test@123"), cipher.Encrypt("Test@123"));
        }

        [Fact]
        public void Encrypt_ValueWithANulCharacter_IsCutThere()
        {
            Assert.Equal(Create().Encrypt("Test@123"), Create().Encrypt("Test@123\0rest"));
        }

        [Fact]
        public void Encrypt_EmptyValue_GivesAnEmptyString()
        {
            Assert.Equal(string.Empty, Create().Encrypt(string.Empty));
        }

        [Fact]
        public void Encrypt_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => Create().Encrypt(null!));
        }

        [Theory]
        [InlineData("", TestInitVector)]
        [InlineData(TestSalt, "")]
        [InlineData(TestSalt, "AAECAwQFBgcICQoLDA0O")]
        [InlineData(TestSalt, "<set-from-environment>")]
        [InlineData(TestSalt, "AAECAwQFBgcICQoLDA0ODxA=")]
        public void Encrypt_SettingsMissingOrIvNotBase64Of16Bytes_ThrowsWithTheSettingNames(string salt, string initVector)
        {
            var exception = Assert.Throws<InvalidOperationException>(() => Create(salt, initVector).Encrypt("Test@123"));

            Assert.Equal(ExceptionMessages.LegacyPasswordSettingMissing, exception.Message);
        }
    }
}
