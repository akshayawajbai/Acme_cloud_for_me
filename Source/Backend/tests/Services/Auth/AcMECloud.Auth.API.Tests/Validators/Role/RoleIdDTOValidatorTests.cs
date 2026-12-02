namespace AcMECloud.Auth.API.Tests.Validators.Role
{
    /// <summary>
    /// Tests for <see cref="RoleIdDTOValidator"/>: a positive role identifier.
    /// </summary>
    public sealed class RoleIdDTOValidatorTests
    {
        [Fact]
        public void Validate_PositiveIdentifier_HasNoErrors()
        {
            Assert.True(new RoleIdDTOValidator().Validate(new RoleIdDTO { RoleId = 11 }).IsValid);
        }

        [Fact]
        public void Validate_IdentifierNotPositive_GivesTheMessage()
        {
            Assert.Equal(AuthMessages.RoleIdInvalid, Assert.Single(new RoleIdDTOValidator().Validate(new RoleIdDTO()).Errors).ErrorMessage);
        }
    }
}
