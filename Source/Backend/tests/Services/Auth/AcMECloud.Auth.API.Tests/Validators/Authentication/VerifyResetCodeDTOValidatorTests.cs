namespace AcMECloud.Auth.API.Tests.Validators.Authentication
{
    /// <summary>
    /// Tests for <see cref="VerifyResetCodeDTOValidator"/>: the user name rules and a code of exactly 4 digits.
    /// </summary>
    public sealed class VerifyResetCodeDTOValidatorTests
    {
        private readonly VerifyResetCodeDTOValidator _validator = new();

        [Fact]
        public void Validate_FourDigits_HasNoErrors()
        {
            Assert.True(_validator.Validate(new VerifyResetCodeDTO { UserName = "admin", Code = "0429" }).IsValid);
        }

        [Fact]
        public void Validate_EmptyCode_GivesTheMessage()
        {
            var result = _validator.Validate(new VerifyResetCodeDTO { UserName = "admin", Code = string.Empty });
            Assert.Equal(AuthMessages.ResetCodeRequired, Assert.Single(result.Errors).ErrorMessage);
        }

        [Theory]
        [InlineData("123")]
        [InlineData("12345")]
        [InlineData("12a4")]
        public void Validate_NotFourDigits_GivesTheMessage(string code)
        {
            var result = _validator.Validate(new VerifyResetCodeDTO { UserName = "admin", Code = code });
            Assert.Equal(AuthMessages.ResetCodeFormat, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_EmptyUserName_GivesTheMessage()
        {
            var result = _validator.Validate(new VerifyResetCodeDTO { UserName = string.Empty, Code = "1234" });
            Assert.Equal(AuthMessages.UserNameRequired, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
