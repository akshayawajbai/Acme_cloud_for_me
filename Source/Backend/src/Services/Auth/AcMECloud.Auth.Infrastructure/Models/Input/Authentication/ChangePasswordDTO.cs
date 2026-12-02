namespace AcMECloud.Auth.Infrastructure.Models.Input.Authentication
{
    /// <summary>
    /// Input DTO of Authentication/ChangePassword (the legacy Change Password page, also the forced change after sign-in): the current password
    /// and the new password with its confirmation. The user is the signed-in user (UserContextData), never a value of the request.
    /// </summary>
    public class ChangePasswordDTO: NewPasswordDTO
    {
        /// <summary>
        /// Gets or sets the current password as typed.
        /// </summary>
        public string CurrentPassword { get; set; } = string.Empty;
    }
}
