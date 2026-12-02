namespace AcMECloud.Administration.API.Validators.Ticket
{
    /// <summary>
    /// FluentValidation validator for TicketReplyDTO (Ticket/SaveReply): a positive ticket and a description of at most 1000 characters (the legacy
    /// required it).
    /// </summary>
    public class TicketReplyDTOValidator: AbstractValidator<TicketReplyDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TicketReplyDTOValidator"/> class with the identifier and description rules.
        /// </summary>
        public TicketReplyDTOValidator()
        {
            RuleFor(input => input.TicketId).GreaterThan(0).WithMessage(AdministrationMessages.TicketIdInvalid);
            RuleFor(input => input.Description).NotEmpty().WithMessage(AdministrationMessages.DescriptionRequired)
                .MaximumLength(TicketLimits.DescriptionMaxLength).WithMessage(AdministrationMessages.DescriptionTooLong);
        }
    }
}
