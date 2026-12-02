namespace AcMECloud.Auth.API.Validators.Authentication
{
    /// <summary>
    /// FluentValidation validator for ResetPasswordDTO (Authentication/ResetPassword), mirrored by the sso-login Forgot Password page: the user
    /// name present and short enough, a 4-digit code, and the legacy new-password and confirmation rules of NewPasswordDTOValidator.
    /// </summary>
    public class ResetPasswordDTOValidator: AbstractValidator<ResetPasswordDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ResetPasswordDTOValidator"/> class with the user name, code and password rules.
        /// </summary>
        public ResetPasswordDTOValidator()
        {
            Include(new NewPasswordDTOValidator());
            RuleFor(input => input.UserName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.UserNameRequired).MaximumLength(AuthenticationLimits.UserNameMaxLength).WithMessage(AuthMessages.UserNameTooLong);
            RuleFor(input => input.Code).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.ResetCodeRequired).Matches(AuthenticationLimits.ResetCodePattern).WithMessage(AuthMessages.ResetCodeFormat);
        }
    }
}
