namespace AcMECloud.Auth.API.Validators.User
{
    /// <summary>
    /// FluentValidation validator for UserIdDTO (User/GetUserById, User/ResetUserPassword, User/DeleteUser): a positive user identifier.
    /// </summary>
    public class UserIdDTOValidator: AbstractValidator<UserIdDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserIdDTOValidator"/> class with the identifier rule.
        /// </summary>
        public UserIdDTOValidator()
        {
            RuleFor(input => input.UserId).GreaterThan(0).WithMessage(UserManagementMessages.UserIdInvalid);
        }
    }
}
