namespace AcMECloud.Administration.API.Tests.Validators.Ticket
{
    /// <summary>
    /// Tests for <see cref="TicketReplyDTOValidator"/>: a positive ticket and a required description of at most 1000 characters.
    /// </summary>
    public sealed class TicketReplyDTOValidatorTests
    {
        [Fact]
        public void Validate_MissingOrBlankDescription_GivesTheMessage()
        {
            Assert.Equal(AdministrationMessages.DescriptionRequired, Assert.Single(new TicketReplyDTOValidator().Validate(new TicketReplyDTO { TicketId = 1, Description = "  " }).Errors).ErrorMessage);
            Assert.Equal(AdministrationMessages.DescriptionRequired, Assert.Single(new TicketReplyDTOValidator().Validate(new TicketReplyDTO { TicketId = 1 }).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_DescriptionTooLong_GivesTheMessage()
        {
            var result = new TicketReplyDTOValidator().Validate(new TicketReplyDTO { TicketId = 1, Description = new string('d', TicketColumnLengths.Description + 1) });
            Assert.Equal(AdministrationMessages.DescriptionTooLong, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_TicketAndText_IsValid()
        {
            Assert.True(new TicketReplyDTOValidator().Validate(new TicketReplyDTO { TicketId = 1, Description = new string('d', TicketColumnLengths.Description) }).IsValid);
        }
    }
}
