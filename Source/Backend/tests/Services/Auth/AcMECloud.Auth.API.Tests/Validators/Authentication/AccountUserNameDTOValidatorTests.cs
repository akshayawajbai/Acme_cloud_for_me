namespace AcMECloud.Auth.API.Tests.Validators.Authentication
{
    /// <summary>
    /// Tests for <see cref="AccountUserNameDTOValidator"/>: the user name present and at most AuthenticationLimits.UserNameMaxLength characters.
    /// </summary>
    public sealed class AccountUserNameDTOValidatorTests
    {
        private readonly AccountUserNameDTOValidator _validator = new();

        [Fact]
        public void Validate_ValidInput_HasNoErrors()
        {
            Assert.True(_validator.Validate(new AccountUserNameDTO { UserName = "admin" }).IsValid);
        }

        [Fact]
        public void Validate_EmptyUserName_GivesTheMessage()
        {
            var result = _validator.Validate(new AccountUserNameDTO { UserName = string.Empty });
            Assert.Equal(AuthMessages.UserNameRequired, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_UserNameTooLong_GivesTheMessage()
        {
            var result = _validator.Validate(new AccountUserNameDTO { UserName = new string('a', AuthenticationLimits.UserNameMaxLength + 1) });
            Assert.Equal(AuthMessages.UserNameTooLong, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
