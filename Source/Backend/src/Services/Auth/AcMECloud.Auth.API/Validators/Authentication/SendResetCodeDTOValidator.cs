namespace AcMECloud.Auth.API.Validators.Authentication
{
    /// <summary>
    /// FluentValidation validator for SendResetCodeDTO (Authentication/SendResetCode): the user name rules and a channel that is one of
    /// ResetCodeChannels.All ("Sms" or "Email").
    /// </summary>
    public class SendResetCodeDTOValidator: AbstractValidator<SendResetCodeDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SendResetCodeDTOValidator"/> class with the user name and channel rules.
        /// </summary>
        public SendResetCodeDTOValidator()
        {
            Include(new AccountUserNameDTOValidator());
            RuleFor(input => input.Channel).Must(channel => ResetCodeChannels.All.Contains(channel, StringComparer.Ordinal)).WithMessage(AuthMessages.ResetChannelInvalid);
        }
    }
}
