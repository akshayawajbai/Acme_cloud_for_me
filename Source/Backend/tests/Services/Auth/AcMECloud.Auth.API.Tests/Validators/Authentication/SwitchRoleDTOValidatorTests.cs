namespace AcMECloud.Auth.API.Tests.Validators.Authentication
{
    /// <summary>
    /// Tests for <see cref="SwitchRoleDTOValidator"/>: the role identifier is greater than zero.
    /// </summary>
    public sealed class SwitchRoleDTOValidatorTests
    {
        private readonly SwitchRoleDTOValidator _validator = new();

        [Fact]
        public void Validate_PositiveRole_HasNoErrors()
        {
            Assert.True(_validator.Validate(new SwitchRoleDTO { RoleId = 1 }).IsValid);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validate_RoleNotPositive_GivesTheMessage(int roleId)
        {
            var result = _validator.Validate(new SwitchRoleDTO { RoleId = roleId });

            Assert.Equal(AuthMessages.RoleIdInvalid, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
