namespace AcMECloud.Administration.API.Tests.Validators.Ticket
{
    /// <summary>
    /// Tests for <see cref="TicketStatusDTOValidator"/>: a positive ticket and the statuses of the legacy buttons (2, 3, 4).
    /// </summary>
    public sealed class TicketStatusDTOValidatorTests
    {
        [Theory]
        [InlineData(2, true)]
        [InlineData(3, true)]
        [InlineData(4, true)]
        [InlineData(1, false)]
        [InlineData(0, false)]
        [InlineData(5, false)]
        public void Validate_OnlyTheLegacyButtons_AreValid(int status, bool valid)
        {
            var result = new TicketStatusDTOValidator().Validate(new TicketStatusDTO { TicketId = 1, Status = status });
            Assert.Equal(valid, result.IsValid);
            if (!valid)
            {
                Assert.Equal(AdministrationMessages.StatusInvalid, Assert.Single(result.Errors).ErrorMessage);
            }
        }
    }
}
