namespace AcMECloud.Auth.API.Validators.Authentication
{
    /// <summary>
    /// FluentValidation validator for AccountUserNameDTO (Authentication/ForgotPassword) and the user name of the inputs built on it: present and
    /// at most AuthenticationLimits.UserNameMaxLength characters (user_info.USER_NAME is varchar 50).
    /// </summary>
    public class AccountUserNameDTOValidator: AbstractValidator<AccountUserNameDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccountUserNameDTOValidator"/> class with the user name rules.
        /// </summary>
        public AccountUserNameDTOValidator()
        {
            RuleFor(input => input.UserName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.UserNameRequired).MaximumLength(AuthenticationLimits.UserNameMaxLength).WithMessage(AuthMessages.UserNameTooLong);
        }
    }
}
