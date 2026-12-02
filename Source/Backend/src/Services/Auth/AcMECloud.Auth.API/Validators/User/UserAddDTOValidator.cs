namespace AcMECloud.Auth.API.Validators.User
{
    /// <summary>
    /// FluentValidation validator for UserAddDTO (User/SaveUser): the rules of UserBaseDTOValidator, the user name required (50), the password
    /// required (50) matching the legacy rule of the user form (UserLimits.PasswordPattern), and the confirmation equal to it.
    /// </summary>
    public class UserAddDTOValidator: AbstractValidator<UserAddDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserAddDTOValidator"/> class with the legacy rules of a new user.
        /// </summary>
        public UserAddDTOValidator()
        {
            Include(new UserBaseDTOValidator());
            RuleFor(input => input.UserName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.UserNameRequired).MaximumLength(UserLimits.UserNameMaxLength).WithMessage(AuthMessages.UserNameTooLong);
            RuleFor(input => input.Password).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(AuthMessages.PasswordRequired).MaximumLength(UserLimits.PasswordMaxLength).WithMessage(UserManagementMessages.PasswordTooLong).Matches(UserLimits.PasswordPattern).WithMessage(UserManagementMessages.PasswordPolicy);
            RuleFor(input => input.ConfirmPassword).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(UserManagementMessages.ConfirmPasswordRequired).Equal(input => input.Password, StringComparer.Ordinal).WithMessage(UserManagementMessages.PasswordMismatch);
        }
    }
}
