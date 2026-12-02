namespace AcMECloud.Auth.API.Tests.Validators.Authentication
{
    /// <summary>
    /// Tests for <see cref="SendResetCodeDTOValidator"/>: the user name rules and a channel that is "Sms" or "Email" (case-sensitive).
    /// </summary>
    public sealed class SendResetCodeDTOValidatorTests
    {
        private readonly SendResetCodeDTOValidator _validator = new();

        [Theory]
        [InlineData(ResetCodeChannels.Sms)]
        [InlineData(ResetCodeChannels.Email)]
        public void Validate_KnownChannel_HasNoErrors(string channel)
        {
            Assert.True(_validator.Validate(new SendResetCodeDTO { UserName = "admin", Channel = channel }).IsValid);
        }

        [Theory]
        [InlineData("")]
        [InlineData("email")]
        [InlineData("Phone")]
        public void Validate_UnknownChannel_GivesTheMessage(string channel)
        {
            var result = _validator.Validate(new SendResetCodeDTO { UserName = "admin", Channel = channel });
            Assert.Equal(AuthMessages.ResetChannelInvalid, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_EmptyUserName_GivesTheMessage()
        {
            var result = _validator.Validate(new SendResetCodeDTO { UserName = string.Empty, Channel = ResetCodeChannels.Email });
            Assert.Equal(AuthMessages.UserNameRequired, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
