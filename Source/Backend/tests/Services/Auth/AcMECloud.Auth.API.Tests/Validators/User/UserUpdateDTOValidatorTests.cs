namespace AcMECloud.Auth.API.Tests.Validators.User
{
    /// <summary>
    /// Tests for <see cref="UserUpdateDTOValidator"/>: the user form rules and a positive user identifier.
    /// </summary>
    public sealed class UserUpdateDTOValidatorTests
    {
        private readonly UserUpdateDTOValidator _validator = new();

        /// <summary>
        /// A valid update.
        /// </summary>
        private static UserUpdateDTO Valid()
        {
            return new UserUpdateDTO { UserId = 2, FirstName = "Alex", RoleId = 10, ContactNo = "9876543210", EmailId = "alex@example.org" };
        }

        [Fact]
        public void Validate_ValidInput_HasNoErrors()
        {
            Assert.True(_validator.Validate(Valid()).IsValid);
        }

        [Fact]
        public void Validate_IdentifierNotPositive_GivesTheMessage()
        {
            var input = Valid();
            input.UserId = 0;
            Assert.Equal(UserManagementMessages.UserIdInvalid, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_IncludesTheUserFormRules()
        {
            var input = Valid();
            input.ContactNo = "123";
            Assert.Equal(UserManagementMessages.ContactNoLength, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }
    }
}
