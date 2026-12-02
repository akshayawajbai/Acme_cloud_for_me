namespace AcMECloud.Auth.API.Tests.Validators.Authentication
{
    /// <summary>
    /// Tests for <see cref="ChangePasswordDTOValidator"/>: the current password present and short enough, and the new-password rules.
    /// </summary>
    public sealed class ChangePasswordDTOValidatorTests
    {
        private readonly ChangePasswordDTOValidator _validator = new();

        [Fact]
        public void Validate_ValidInput_HasNoErrors()
        {
            Assert.True(_validator.Validate(new ChangePasswordDTO { CurrentPassword = "old", NewPassword = "abcdef1$", ConfirmPassword = "abcdef1$" }).IsValid);
        }

        [Fact]
        public void Validate_EmptyCurrentPassword_GivesTheMessage()
        {
            var result = _validator.Validate(new ChangePasswordDTO { CurrentPassword = string.Empty, NewPassword = "abcdef1$", ConfirmPassword = "abcdef1$" });
            Assert.Equal(AuthMessages.PasswordRequired, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_CurrentPasswordTooLong_GivesTheMessage()
        {
            var result = _validator.Validate(new ChangePasswordDTO { CurrentPassword = new string('a', AuthenticationLimits.PasswordMaxLength + 1), NewPassword = "abcdef1$", ConfirmPassword = "abcdef1$" });
            Assert.Equal(AuthMessages.PasswordTooLong, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_ConfirmationDiffers_GivesTheMessage()
        {
            var result = _validator.Validate(new ChangePasswordDTO { CurrentPassword = "old", NewPassword = "abcdef1$", ConfirmPassword = "abcdef1#" });
            Assert.Equal(AuthMessages.ConfirmPasswordMismatch, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
