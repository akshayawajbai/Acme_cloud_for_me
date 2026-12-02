namespace AcMECloud.Auth.API.Validators.User
{
    /// <summary>
    /// FluentValidation validator for UserStatusDTO (User/UpdateUserStatus): the rules of UserIdDTOValidator; IsActive is a boolean and needs none.
    /// </summary>
    public class UserStatusDTOValidator: AbstractValidator<UserStatusDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserStatusDTOValidator"/> class with the identifier rule.
        /// </summary>
        public UserStatusDTOValidator()
        {
            Include(new UserIdDTOValidator());
        }
    }
}
