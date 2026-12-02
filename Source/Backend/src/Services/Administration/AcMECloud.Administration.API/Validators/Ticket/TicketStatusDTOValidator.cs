namespace AcMECloud.Administration.API.Validators.Ticket
{
    /// <summary>
    /// FluentValidation validator for TicketStatusDTO (Ticket/UpdateTicketStatus): a positive ticket and one of the statuses of the legacy buttons
    /// (2 Completed, 3 In Progress, 4 Clarification).
    /// </summary>
    public class TicketStatusDTOValidator: AbstractValidator<TicketStatusDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TicketStatusDTOValidator"/> class with the identifier and status rules.
        /// </summary>
        public TicketStatusDTOValidator()
        {
            RuleFor(input => input.TicketId).GreaterThan(0).WithMessage(AdministrationMessages.TicketIdInvalid);
            RuleFor(input => input.Status).InclusiveBetween(TicketCodes.StatusCompleted, TicketCodes.StatusClarification).WithMessage(AdministrationMessages.StatusInvalid);
        }
    }
}
