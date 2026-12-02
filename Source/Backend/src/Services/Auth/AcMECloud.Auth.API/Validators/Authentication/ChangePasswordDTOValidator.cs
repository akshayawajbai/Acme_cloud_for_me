namespace AcMECloud.Auth.API.Validators.Authentication
{
    /// <summary>
    /// FluentValidation validator for ChangePasswordDTO (Authentication/ChangePassword), mirrored by the admin Change Password page: the current
    /// password present and short enough, and the legacy new-password and confirmation rules of NewPasswordDTOValidator.
    /// </summary>
    public class ChangePasswordDTOValidator: AbstractValidator<ChangePasswordDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangePasswordDTOValidator"/> class with the current-password and new-password rules.
        /// </summary>
        public ChangePasswordDTOValidator()
        {
            Include(new NewPasswordDTOValidator());
            RuleFor(input => input.CurrentPassword).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.PasswordRequired).MaximumLength(AuthenticationLimits.PasswordMaxLength).WithMessage(AuthMessages.PasswordTooLong);
        }
    }
}
