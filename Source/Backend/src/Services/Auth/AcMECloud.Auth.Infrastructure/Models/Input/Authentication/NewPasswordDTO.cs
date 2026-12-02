namespace AcMECloud.Auth.Infrastructure.Models.Input.Authentication
{
    /// <summary>
    /// The new password and its confirmation, shared by Authentication/ResetPassword and Authentication/ChangePassword. Never logged or returned.
    /// </summary>
    public class NewPasswordDTO
    {
        /// <summary>
        /// Gets or sets the new password as typed (never trimmed).
        /// </summary>
        public string NewPassword { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the confirmation of the new password as typed.
        /// </summary>
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
