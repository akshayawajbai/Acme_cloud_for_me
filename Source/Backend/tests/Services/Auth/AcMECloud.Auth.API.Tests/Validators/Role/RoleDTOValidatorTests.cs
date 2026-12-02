namespace AcMECloud.Auth.API.Tests.Validators.Role
{
    /// <summary>
    /// Tests for <see cref="RoleDTOValidator"/>: the role name required and at most 30 characters (legacy box).
    /// </summary>
    public sealed class RoleDTOValidatorTests
    {
        private readonly RoleDTOValidator _validator = new();

        [Fact]
        public void Validate_ValidName_HasNoErrors()
        {
            Assert.True(_validator.Validate(new RoleDTO { RoleName = new string('a', RoleLimits.RoleNameMaxLength) }).IsValid);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Validate_NameEmpty_GivesTheMessage(string roleName)
        {
            Assert.Equal(UserManagementMessages.RoleNameRequired, Assert.Single(_validator.Validate(new RoleDTO { RoleName = roleName }).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_NameTooLong_GivesTheMessage()
        {
            var result = _validator.Validate(new RoleDTO { RoleName = new string('a', RoleLimits.RoleNameMaxLength + 1) });
            Assert.Equal(UserManagementMessages.RoleNameTooLong, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
