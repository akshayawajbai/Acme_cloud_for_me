namespace AcMECloud.Auth.API.Validators.Authentication
{
    /// <summary>
    /// FluentValidation validator for NewPasswordDTO, included by ResetPasswordDTOValidator and ChangePasswordDTOValidator: the legacy password
    /// rule (AuthenticationLimits.PasswordPattern, at most AuthenticationLimits.PasswordMaxLength characters) and a confirmation equal to it.
    /// </summary>
    public class NewPasswordDTOValidator: AbstractValidator<NewPasswordDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewPasswordDTOValidator"/> class with the legacy password and confirmation rules.
        /// </summary>
        public NewPasswordDTOValidator()
        {
            RuleFor(input => input.NewPassword).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.NewPasswordRequired).MaximumLength(AuthenticationLimits.PasswordMaxLength).WithMessage(AuthMessages.PasswordTooLong).Matches(AuthenticationLimits.PasswordPattern).WithMessage(AuthMessages.NewPasswordPolicy);
            RuleFor(input => input.ConfirmPassword).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.ConfirmPasswordRequired).Equal(input => input.NewPassword, StringComparer.Ordinal).WithMessage(AuthMessages.ConfirmPasswordMismatch);
        }
    }
}
