namespace AcMECloud.Administration.API.Validators.Ticket
{
    /// <summary>
    /// FluentValidation validator for TicketIdDTO (Ticket/GetTicketById, Ticket/DeleteTicket): a positive ticket identifier.
    /// </summary>
    public class TicketIdDTOValidator: AbstractValidator<TicketIdDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TicketIdDTOValidator"/> class with the identifier rule.
        /// </summary>
        public TicketIdDTOValidator()
        {
            RuleFor(input => input.TicketId).GreaterThan(0).WithMessage(AdministrationMessages.TicketIdInvalid);
        }
    }
}
