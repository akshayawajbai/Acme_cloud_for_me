namespace AcMECloud.Auth.API.Tests.Validators.User
{
    /// <summary>
    /// Tests for <see cref="UserIdDTOValidator"/>: a positive user identifier.
    /// </summary>
    public sealed class UserIdDTOValidatorTests
    {
        [Fact]
        public void Validate_PositiveIdentifier_HasNoErrors()
        {
            Assert.True(new UserIdDTOValidator().Validate(new UserIdDTO { UserId = 2 }).IsValid);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validate_IdentifierNotPositive_GivesTheMessage(int userId)
        {
            var result = new UserIdDTOValidator().Validate(new UserIdDTO { UserId = userId });
            Assert.Equal(UserManagementMessages.UserIdInvalid, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
