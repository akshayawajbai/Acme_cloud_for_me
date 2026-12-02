namespace AcMECloud.Auth.API.Tests.Validators.Authentication
{
    /// <summary>
    /// Tests for <see cref="ResetPasswordDTOValidator"/>: the user name, a 4-digit code and the new-password rules of NewPasswordDTOValidator.
    /// </summary>
    public sealed class ResetPasswordDTOValidatorTests
    {
        private readonly ResetPasswordDTOValidator _validator = new();

        [Fact]
        public void Validate_ValidInput_HasNoErrors()
        {
            Assert.True(_validator.Validate(new ResetPasswordDTO { UserName = "admin", Code = "1234", NewPassword = "abcdef1$", ConfirmPassword = "abcdef1$" }).IsValid);
        }

        [Fact]
        public void Validate_EmptyUserName_GivesTheMessage()
        {
            var result = _validator.Validate(new ResetPasswordDTO { UserName = string.Empty, Code = "1234", NewPassword = "abcdef1$", ConfirmPassword = "abcdef1$" });
            Assert.Equal(AuthMessages.UserNameRequired, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_BadCode_GivesTheMessage()
        {
            var result = _validator.Validate(new ResetPasswordDTO { UserName = "admin", Code = "12", NewPassword = "abcdef1$", ConfirmPassword = "abcdef1$" });
            Assert.Equal(AuthMessages.ResetCodeFormat, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_WeakPassword_GivesThePolicyMessage()
        {
            var result = _validator.Validate(new ResetPasswordDTO { UserName = "admin", Code = "1234", NewPassword = "abcdefgh", ConfirmPassword = "abcdefgh" });
            Assert.Equal(AuthMessages.NewPasswordPolicy, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
