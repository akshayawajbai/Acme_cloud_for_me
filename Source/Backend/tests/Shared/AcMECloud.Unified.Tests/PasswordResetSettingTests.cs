namespace AcMECloud.Unified.Tests
{
    /// <summary>
    /// Tests for <see cref="PasswordResetSetting"/>: the section name, the trimmed value and binding from configuration.
    /// </summary>
    public class PasswordResetSettingTests
    {
        [Fact]
        public void SectionName_IsTheConfigurationKey()
        {
            Assert.Equal("PasswordReset", PasswordResetSetting.SectionName);
        }

        [Fact]
        public void Defaults_AreEmptySoAMissingValueIsFoundOnFirstUse()
        {
            Assert.Equal(string.Empty, new PasswordResetSetting().ResetUrl);
        }

        [Fact]
        public void Values_AreTrimmedAndNullBecomesEmpty()
        {
            var reset = new PasswordResetSetting { ResetUrl = "  https://example.org/reset  " };
            var empty = new PasswordResetSetting { ResetUrl = null! };

            Assert.Equal("https://example.org/reset", reset.ResetUrl);
            Assert.Equal(string.Empty, empty.ResetUrl);
        }

        [Fact]
        public void Binding_ReadsTheSectionFromConfiguration()
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PasswordReset:ResetUrl"] = "https://example.org/reset"
            }).Build();

            var reset = configuration.GetSection(PasswordResetSetting.SectionName).Get<PasswordResetSetting>();

            Assert.Equal("https://example.org/reset", reset!.ResetUrl);
        }
    }
}
