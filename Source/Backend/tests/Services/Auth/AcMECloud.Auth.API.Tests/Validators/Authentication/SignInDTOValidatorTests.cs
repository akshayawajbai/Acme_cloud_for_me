namespace AcMECloud.Auth.API.Tests.Validators.Authentication
{
    /// <summary>
    /// Tests for <see cref="SignInDTOValidator"/>: head-office code, user name and password present and within their limits.
    /// </summary>
    public sealed class SignInDTOValidatorTests
    {
        private readonly SignInDTOValidator _validator = new();

        [Fact]
        public void Validate_ValidInput_HasNoErrors()
        {
            Assert.True(_validator.Validate(new SignInDTO { HeadOfficeCode = "portal", UserName = "admin", Password = "a" }).IsValid);
        }

        [Fact]
        public void Validate_EmptyHeadOfficeCode_GivesTheMessage()
        {
            var result = _validator.Validate(new SignInDTO { HeadOfficeCode = string.Empty, UserName = "admin", Password = "a" });
            Assert.Equal(AuthMessages.HeadOfficeCodeRequired, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_HeadOfficeCodeTooLong_GivesTheMessage()
        {
            var result = _validator.Validate(new SignInDTO { HeadOfficeCode = new string('a', AuthenticationLimits.HeadOfficeCodeMaxLength + 1), UserName = "admin", Password = "a" });
            Assert.Equal(AuthMessages.HeadOfficeCodeTooLong, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_EmptyUserName_GivesTheMessage()
        {
            var result = _validator.Validate(new SignInDTO { HeadOfficeCode = "portal", UserName = string.Empty, Password = "a" });
            Assert.Equal(AuthMessages.UserNameRequired, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_EmptyPassword_GivesTheMessage()
        {
            var result = _validator.Validate(new SignInDTO { HeadOfficeCode = "portal", UserName = "admin", Password = string.Empty });
            Assert.Equal(AuthMessages.PasswordRequired, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_PasswordTooLong_GivesTheMessage()
        {
            var result = _validator.Validate(new SignInDTO { HeadOfficeCode = "portal", UserName = "admin", Password = new string('a', AuthenticationLimits.PasswordMaxLength + 1) });
            Assert.Equal(AuthMessages.PasswordTooLong, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
