namespace AcMECloud.Administration.API.Tests.Validators.Ticket
{
    /// <summary>
    /// Tests for <see cref="TicketUpdateDTOValidator"/>: a positive identifier, a required subject of at most 250 and a required description of at most 1000 characters.
    /// </summary>
    public sealed class TicketUpdateDTOValidatorTests
    {
        [Fact]
        public void Validate_MissingSubjectAndDescription_GiveTheirMessages()
        {
            var result = new TicketUpdateDTOValidator().Validate(new TicketUpdateDTO { TicketId = 1 });
            Assert.Equal([AdministrationMessages.SubjectRequired, AdministrationMessages.DescriptionRequired], result.Errors.Select(error => error.ErrorMessage));
        }

        [Fact]
        public void Validate_SubjectTooLong_GivesTheMessage()
        {
            var result = new TicketUpdateDTOValidator().Validate(new TicketUpdateDTO { TicketId = 1, Subject = new string('s', TicketColumnLengths.Subject + 1), Description = "D" });
            Assert.Equal(AdministrationMessages.SubjectTooLong, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
