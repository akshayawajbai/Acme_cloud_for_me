namespace AcMECloud.Auth.API.Tests.Validators.Authentication
{
    /// <summary>
    /// Tests for <see cref="ExchangeSsoCodeDTOValidator"/>: code required and length; portal one of the three portal names, case-sensitive.
    /// </summary>
    public sealed class ExchangeSsoCodeDTOValidatorTests
    {
        private readonly ExchangeSsoCodeDTOValidator _validator = new();

        [Theory]
        [InlineData(SsoPortals.Admin)]
        [InlineData(SsoPortals.HeadOffice)]
        [InlineData(SsoPortals.BranchOffice)]
        public void Validate_EveryPortal_HasNoErrors(string portal)
        {
            Assert.True(_validator.Validate(new ExchangeSsoCodeDTO { Code = "abc", Portal = portal }).IsValid);
        }

        [Fact]
        public void Validate_EmptyCode_GivesTheMessage()
        {
            var result = _validator.Validate(new ExchangeSsoCodeDTO { Code = string.Empty, Portal = SsoPortals.Admin });

            Assert.Equal(AuthMessages.SsoCodeRequired, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_CodeTooLong_GivesTheMessage()
        {
            var result = _validator.Validate(new ExchangeSsoCodeDTO { Code = new string('a', AuthenticationLimits.SsoCodeMaxLength + 1), Portal = SsoPortals.Admin });

            Assert.Equal(AuthMessages.SsoCodeTooLong, Assert.Single(result.Errors).ErrorMessage);
        }

        [Theory]
        [InlineData("")]
        [InlineData("admin")]
        [InlineData("Branch")]
        public void Validate_UnknownPortal_GivesTheMessage(string portal)
        {
            var result = _validator.Validate(new ExchangeSsoCodeDTO { Code = "abc", Portal = portal });

            Assert.Equal(AuthMessages.PortalInvalid, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
