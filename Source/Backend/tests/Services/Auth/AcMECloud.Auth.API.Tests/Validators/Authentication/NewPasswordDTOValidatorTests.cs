namespace AcMECloud.Auth.API.Tests.Validators.Authentication
{
    /// <summary>
    /// Tests for <see cref="NewPasswordDTOValidator"/>: the legacy password rule (8 or more characters with a letter, a digit and one of
    /// $ @ ! % ^ ( ) * # ? &amp;, only those characters; a hyphen is not allowed) and the confirmation.
    /// </summary>
    public sealed class NewPasswordDTOValidatorTests
    {
        private readonly NewPasswordDTOValidator _validator = new();

        [Theory]
        [InlineData("abcdef1$")]
        [InlineData("Admin@2026")]
        [InlineData("x9(y)*#?&!%^")]
        public void Validate_LegacyRuleMet_HasNoErrors(string password)
        {
            Assert.True(_validator.Validate(new NewPasswordDTO { NewPassword = password, ConfirmPassword = password }).IsValid);
        }

        [Theory]
        [InlineData("abc1$")]
        [InlineData("abcdefgh1")]
        [InlineData("abcdefg$")]
        [InlineData("12345678$")]
        [InlineData("abcdef1-")]
        [InlineData("abcdef1$ ")]
        [InlineData("abcdef1$-")]
        public void Validate_LegacyRuleBroken_GivesThePolicyMessage(string password)
        {
            var result = _validator.Validate(new NewPasswordDTO { NewPassword = password, ConfirmPassword = password });
            Assert.Equal(AuthMessages.NewPasswordPolicy, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_EmptyNewPassword_GivesTheMessage()
        {
            var result = _validator.Validate(new NewPasswordDTO { NewPassword = string.Empty, ConfirmPassword = "x" });
            Assert.Contains(result.Errors, error => error.ErrorMessage == AuthMessages.NewPasswordRequired);
        }

        [Fact]
        public void Validate_NewPasswordTooLong_GivesTheMessage()
        {
            string password = "a1$" + new string('b', AuthenticationLimits.PasswordMaxLength);
            var result = _validator.Validate(new NewPasswordDTO { NewPassword = password, ConfirmPassword = password });
            Assert.Equal(AuthMessages.PasswordTooLong, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_EmptyConfirmation_GivesTheMessage()
        {
            var result = _validator.Validate(new NewPasswordDTO { NewPassword = "abcdef1$", ConfirmPassword = string.Empty });
            Assert.Equal(AuthMessages.ConfirmPasswordRequired, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_ConfirmationDiffers_GivesTheMessage()
        {
            var result = _validator.Validate(new NewPasswordDTO { NewPassword = "abcdef1$", ConfirmPassword = "abcdef1#" });
            Assert.Equal(AuthMessages.ConfirmPasswordMismatch, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
