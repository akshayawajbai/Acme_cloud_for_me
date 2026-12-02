namespace AcMECloud.Auth.Infrastructure.Models.Input.Authentication
{
    /// <summary>
    /// Input DTO of Authentication/ResetPassword, the last step of the legacy forgot-password page: the user name, the confirmation code that
    /// was sent and verified, and the new password with its confirmation.
    /// </summary>
    public class ResetPasswordDTO: NewPasswordDTO
    {
        /// <summary>
        /// Gets or sets the user name (user_info.USER_NAME).
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the confirmation code that was sent and verified.
        /// </summary>
        public string Code { get; set; } = string.Empty;
    }
}
