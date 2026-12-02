namespace AcMECloud.Administration.API.Tests.Validators.Ticket
{
    /// <summary>
    /// Tests for <see cref="TicketIdDTOValidator"/>: a positive ticket identifier.
    /// </summary>
    public sealed class TicketIdDTOValidatorTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validate_NotPositive_GivesTheMessage(int ticketId)
        {
            var result = new TicketIdDTOValidator().Validate(new TicketIdDTO { TicketId = ticketId });
            Assert.Equal(AdministrationMessages.TicketIdInvalid, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_Positive_IsValid()
        {
            Assert.True(new TicketIdDTOValidator().Validate(new TicketIdDTO { TicketId = 1 }).IsValid);
        }
    }
}
