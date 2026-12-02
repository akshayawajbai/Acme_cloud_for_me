namespace AcMECloud.Auth.API.Tests.Validators.User
{
    /// <summary>
    /// Tests for <see cref="UserAddDTOValidator"/>: the user form rules, the user name, the legacy password rule of the user form and the
    /// confirmation, each failing rule with its message.
    /// </summary>
    public sealed class UserAddDTOValidatorTests
    {
        private readonly UserAddDTOValidator _validator = new();

        /// <summary>
        /// A valid new user.
        /// </summary>
        private static UserAddDTO Valid()
        {
            return new UserAddDTO { FirstName = "Carl", RoleId = 11, ContactNo = "9876543210", EmailId = "carl@example.org", UserName = "carl", Password = "Carl@123", ConfirmPassword = "Carl@123" };
        }

        [Fact]
        public void Validate_ValidInput_HasNoErrors()
        {
            Assert.True(_validator.Validate(Valid()).IsValid);
        }

        [Fact]
        public void Validate_IncludesTheUserFormRules()
        {
            var input = Valid();
            input.FirstName = string.Empty;
            Assert.Equal(UserManagementMessages.FirstNameRequired, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_UserNameEmpty_GivesTheMessage()
        {
            var input = Valid();
            input.UserName = string.Empty;
            Assert.Equal(AuthMessages.UserNameRequired, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_UserNameTooLong_GivesTheMessage()
        {
            var input = Valid();
            input.UserName = new string('a', UserLimits.UserNameMaxLength + 1);
            Assert.Equal(AuthMessages.UserNameTooLong, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_PasswordEmpty_GivesTheMessage()
        {
            var input = Valid();
            input.Password = string.Empty;
            input.ConfirmPassword = string.Empty;
            Assert.Contains(_validator.Validate(input).Errors, error => error.ErrorMessage == AuthMessages.PasswordRequired);
        }

        [Theory]
        [InlineData("abcdefgh")]
        [InlineData("abcdef12")]
        [InlineData("abc^def1")]
        [InlineData("ab1@")]
        public void Validate_PasswordBreaksTheLegacyRule_GivesTheMessage(string password)
        {
            var input = Valid();
            input.Password = password;
            input.ConfirmPassword = password;
            Assert.Equal(UserManagementMessages.PasswordPolicy, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_PasswordTooLong_GivesTheMessage()
        {
            var input = Valid();
            input.Password = "Aa1@" + new string('a', UserLimits.PasswordMaxLength);
            input.ConfirmPassword = input.Password;
            Assert.Equal(UserManagementMessages.PasswordTooLong, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_ConfirmationEmpty_GivesTheMessage()
        {
            var input = Valid();
            input.ConfirmPassword = string.Empty;
            Assert.Equal(UserManagementMessages.ConfirmPasswordRequired, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_ConfirmationDiffers_GivesTheMessage()
        {
            var input = Valid();
            input.ConfirmPassword = "Carl@124";
            Assert.Equal(UserManagementMessages.PasswordMismatch, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }
    }
}
