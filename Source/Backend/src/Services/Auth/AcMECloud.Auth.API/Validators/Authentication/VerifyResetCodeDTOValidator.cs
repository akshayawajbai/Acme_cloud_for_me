namespace AcMECloud.Auth.API.Validators.Authentication
{
    /// <summary>
    /// FluentValidation validator for VerifyResetCodeDTO (Authentication/VerifyResetCode): the user name rules and a code of 4 digits
    /// (AuthenticationLimits.ResetCodePattern).
    /// </summary>
    public class VerifyResetCodeDTOValidator: AbstractValidator<VerifyResetCodeDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VerifyResetCodeDTOValidator"/> class with the user name and code rules.
        /// </summary>
        public VerifyResetCodeDTOValidator()
        {
            Include(new AccountUserNameDTOValidator());
            RuleFor(input => input.Code).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.ResetCodeRequired).Matches(AuthenticationLimits.ResetCodePattern).WithMessage(AuthMessages.ResetCodeFormat);
        }
    }
}
