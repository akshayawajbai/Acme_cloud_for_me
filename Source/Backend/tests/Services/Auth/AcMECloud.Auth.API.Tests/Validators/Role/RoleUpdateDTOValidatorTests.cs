namespace AcMECloud.Auth.API.Tests.Validators.Role
{
    /// <summary>
    /// Tests for <see cref="RoleUpdateDTOValidator"/>: the role name rules and a positive role identifier.
    /// </summary>
    public sealed class RoleUpdateDTOValidatorTests
    {
        private readonly RoleUpdateDTOValidator _validator = new();

        [Fact]
        public void Validate_ValidInput_HasNoErrors()
        {
            Assert.True(_validator.Validate(new RoleUpdateDTO { RoleId = 11, RoleName = "CRM" }).IsValid);
        }

        [Fact]
        public void Validate_IdentifierNotPositive_GivesTheMessage()
        {
            Assert.Equal(AuthMessages.RoleIdInvalid, Assert.Single(_validator.Validate(new RoleUpdateDTO { RoleName = "CRM" }).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_NameEmpty_GivesTheMessage()
        {
            Assert.Equal(UserManagementMessages.RoleNameRequired, Assert.Single(_validator.Validate(new RoleUpdateDTO { RoleId = 11 }).Errors).ErrorMessage);
        }
    }
}
