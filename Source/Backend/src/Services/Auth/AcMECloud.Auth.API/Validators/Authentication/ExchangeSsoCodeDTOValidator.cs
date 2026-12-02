namespace AcMECloud.Auth.API.Validators.Authentication
{
    /// <summary>
    /// FluentValidation validator for ExchangeSsoCodeDTO (Authentication/ExchangeSsoCode): the code is required and at most
    /// AuthenticationLimits.SsoCodeMaxLength characters; the portal is one of SsoPortals.All (case-sensitive).
    /// </summary>
    public class ExchangeSsoCodeDTOValidator: AbstractValidator<ExchangeSsoCodeDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExchangeSsoCodeDTOValidator"/> class with the code and portal rules.
        /// </summary>
        public ExchangeSsoCodeDTOValidator()
        {
            RuleFor(input => input.Code).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.SsoCodeRequired).MaximumLength(AuthenticationLimits.SsoCodeMaxLength).WithMessage(AuthMessages.SsoCodeTooLong);
            RuleFor(input => input.Portal).Must(portal => SsoPortals.All.Contains(portal, StringComparer.Ordinal)).WithMessage(AuthMessages.PortalInvalid);
        }
    }
}
