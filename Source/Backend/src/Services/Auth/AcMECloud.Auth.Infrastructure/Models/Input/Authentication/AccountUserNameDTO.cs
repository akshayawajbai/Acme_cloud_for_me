namespace AcMECloud.Auth.Infrastructure.Models.Input.Authentication
{
    /// <summary>
    /// Input DTO of Authentication/ForgotPassword and the base of the sign-in and reset-code inputs: the user name of user_info.USER_NAME as typed.
    /// </summary>
    public class AccountUserNameDTO
    {
        /// <summary>
        /// Gets or sets the user name (user_info.USER_NAME).
        /// </summary>
        public string UserName { get; set; } = string.Empty;
    }
}
