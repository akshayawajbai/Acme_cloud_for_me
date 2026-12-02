namespace AcMECloud.Auth.API.Validators.Authentication
{
    /// <summary>
    /// FluentValidation validator for SignInDTO (Authentication/SignIn): the user name rules of AccountUserNameDTOValidator, the head-office code
    /// present and at most AuthenticationLimits.HeadOfficeCodeMaxLength characters, and a password present and at most
    /// AuthenticationLimits.PasswordMaxLength characters (the legacy password rule applies when a password is set, not at sign-in).
    /// </summary>
    public class SignInDTOValidator: AbstractValidator<SignInDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SignInDTOValidator"/> class with the sign-in rules.
        /// </summary>
        public SignInDTOValidator()
        {
            Include(new AccountUserNameDTOValidator());
            RuleFor(input => input.HeadOfficeCode).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.HeadOfficeCodeRequired).MaximumLength(AuthenticationLimits.HeadOfficeCodeMaxLength).WithMessage(AuthMessages.HeadOfficeCodeTooLong);
            RuleFor(input => input.Password).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.PasswordRequired).MaximumLength(AuthenticationLimits.PasswordMaxLength).WithMessage(AuthMessages.PasswordTooLong);
        }
    }
}
