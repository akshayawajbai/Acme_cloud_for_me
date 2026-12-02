namespace AcMECloud.Administration.API.Tests.Validators.Ticket
{
    /// <summary>
    /// Tests for <see cref="TicketListQueryDTOValidator"/>: the shared paging rules, filters no longer than their columns and a status filter of 1 to 4.
    /// </summary>
    public sealed class TicketListQueryDTOValidatorTests
    {
        [Fact]
        public void Validate_DefaultsAndFilters_AreValid()
        {
            Assert.True(new TicketListQueryDTOValidator().Validate(new TicketListQueryDTO { HeadOfficeCode = "ABCDEFG", BranchOfficeCode = "ABCDEFGHIJKLMN", Status = 4 }).IsValid);
            Assert.True(new TicketListQueryDTOValidator().Validate(new TicketListQueryDTO()).IsValid);
        }

        [Fact]
        public void Validate_PagingRules_AreIncluded()
        {
            var result = new TicketListQueryDTOValidator().Validate(new TicketListQueryDTO { PageSize = 0 });
            Assert.Equal(ValidationMessages.PageSizeInvalid, Assert.Single(result.Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_FiltersTooLongOrStatusOutOfRange_GiveTheirMessages()
        {
            var result = new TicketListQueryDTOValidator().Validate(new TicketListQueryDTO { HeadOfficeCode = "ABCDEFGH", BranchOfficeCode = new string('b', 15), Status = 5 });
            Assert.Equal([AdministrationMessages.HeadOfficeCodeInvalid, AdministrationMessages.BranchOfficeCodeInvalid, AdministrationMessages.StatusInvalid], result.Errors.Select(error => error.ErrorMessage));
        }
    }
}
