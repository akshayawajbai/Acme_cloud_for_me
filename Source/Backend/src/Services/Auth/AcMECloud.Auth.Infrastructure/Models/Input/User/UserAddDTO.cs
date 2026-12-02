namespace AcMECloud.Auth.Infrastructure.Models.Input.User
{
    /// <summary>
    /// Body of User/SaveUser (legacy UserAdd.aspx, new user): the user form with the user name and the password typed twice. The password is
    /// never logged or returned.
    /// </summary>
    public class UserAddDTO: UserBaseDTO
    {
        /// <summary>
        /// Gets or sets user_info.USER_NAME.
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the password as typed; it is stored encrypted with the existing system's scheme.
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the confirmation of the password as typed.
        /// </summary>
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
