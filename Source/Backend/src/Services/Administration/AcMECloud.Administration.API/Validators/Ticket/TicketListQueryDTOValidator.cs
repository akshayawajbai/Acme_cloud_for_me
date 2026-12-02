namespace AcMECloud.Administration.API.Validators.Ticket
{
    /// <summary>
    /// FluentValidation validator for TicketListQueryDTO (Ticket/GetTickets): the shared paging rules, filters no longer than their columns and a
    /// status filter of 1 to 4.
    /// </summary>
    public class TicketListQueryDTOValidator: AbstractValidator<TicketListQueryDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TicketListQueryDTOValidator"/> class with the paging and filter rules.
        /// </summary>
        public TicketListQueryDTOValidator()
        {
            Include(new PagedQueryDTOValidator());
            RuleFor(input => input.HeadOfficeCode).MaximumLength(TicketLimits.HeadOfficeCodeMaxLength).WithMessage(AdministrationMessages.HeadOfficeCodeInvalid);
            RuleFor(input => input.BranchOfficeCode).MaximumLength(TicketLimits.BranchOfficeCodeMaxLength).WithMessage(AdministrationMessages.BranchOfficeCodeInvalid);
            RuleFor(input => input.Status).InclusiveBetween(TicketCodes.StatusPosted, TicketCodes.StatusClarification).WithMessage(AdministrationMessages.StatusInvalid).When(input => input.Status.HasValue);
        }
    }
}
