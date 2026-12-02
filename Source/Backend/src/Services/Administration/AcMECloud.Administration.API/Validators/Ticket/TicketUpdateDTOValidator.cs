namespace AcMECloud.Administration.API.Validators.Ticket
{
    /// <summary>
    /// FluentValidation validator for TicketUpdateDTO (Ticket/UpdateTicket): a positive identifier, a subject of at most 250 and a description of
    /// at most 1000 characters, both required as in the legacy form.
    /// </summary>
    public class TicketUpdateDTOValidator: AbstractValidator<TicketUpdateDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TicketUpdateDTOValidator"/> class with the identifier, subject and description rules.
        /// </summary>
        public TicketUpdateDTOValidator()
        {
            RuleFor(input => input.TicketId).GreaterThan(0).WithMessage(AdministrationMessages.TicketIdInvalid);
            RuleFor(input => input.Subject).NotEmpty().WithMessage(AdministrationMessages.SubjectRequired)
                .MaximumLength(TicketLimits.SubjectMaxLength).WithMessage(AdministrationMessages.SubjectTooLong);
            RuleFor(input => input.Description).NotEmpty().WithMessage(AdministrationMessages.DescriptionRequired)
                .MaximumLength(TicketLimits.DescriptionMaxLength).WithMessage(AdministrationMessages.DescriptionTooLong);
        }
    }
}
