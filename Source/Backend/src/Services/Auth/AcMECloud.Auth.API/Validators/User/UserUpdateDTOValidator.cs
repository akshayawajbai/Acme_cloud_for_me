namespace AcMECloud.Auth.API.Validators.User
{
    /// <summary>
    /// FluentValidation validator for UserUpdateDTO (User/UpdateUser): the rules of UserBaseDTOValidator and a positive user identifier.
    /// </summary>
    public class UserUpdateDTOValidator: AbstractValidator<UserUpdateDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserUpdateDTOValidator"/> class with the legacy rules of an existing user.
        /// </summary>
        public UserUpdateDTOValidator()
        {
            Include(new UserBaseDTOValidator());
            RuleFor(input => input.UserId).GreaterThan(0).WithMessage(UserManagementMessages.UserIdInvalid);
        }
    }
}
