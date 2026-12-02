namespace AcMECloud.Unified.Tests.LegacyPassword
{
    /// <summary>
    /// Tests for <see cref="LegacyRandomPassword"/>: the existing system's random password, 10 different characters of the legacy alphabet,
    /// never its first character.
    /// </summary>
    public sealed class LegacyRandomPasswordTests
    {
        [Fact]
        public void Generate_Always_GivesTenDifferentCharactersOfTheLegacyAlphabetWithoutItsFirst()
        {
            for (int round = 0; round < 200; round++)
            {
                string password = LegacyRandomPassword.Generate();

                Assert.Equal(LegacyRandomPassword.Length, password.Length);
                Assert.Equal(password.Length, password.Distinct().Count());
                Assert.All(password, character => Assert.True(LegacyRandomPassword.Alphabet[1..].Contains(character, StringComparison.Ordinal)));
            }
        }

        [Fact]
        public void Generate_TwoCalls_GiveDifferentPasswords()
        {
            Assert.NotEqual(LegacyRandomPassword.Generate(), LegacyRandomPassword.Generate());
        }

        [Fact]
        public void Alphabet_IsTheLegacyTextUnchanged()
        {
            Assert.Equal("abcdefghijklmnopqrstuvwxyz0123456989@*#$", LegacyRandomPassword.Alphabet);
        }
    }
}
