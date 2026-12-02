namespace AcMECloud.Auth.API.Tests.Validators.User
{
    /// <summary>
    /// Tests for <see cref="UserStatusDTOValidator"/>: the identifier rule of UserIdDTOValidator; the status is free.
    /// </summary>
    public sealed class UserStatusDTOValidatorTests
    {
        private readonly UserStatusDTOValidator _validator = new();

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Validate_AnyStatus_HasNoErrors(bool isActive)
        {
            Assert.True(_validator.Validate(new UserStatusDTO { UserId = 2, IsActive = isActive }).IsValid);
        }

        [Fact]
        public void Validate_IdentifierNotPositive_GivesTheMessage()
        {
            var result = _validator.Validate(new UserStatusDTO { UserId = 0 });
            Assert.Equal(UserManagementMessages.UserIdInvalid, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
