namespace AcMECloud.Auth.Infrastructure.Models.Input.Authentication
{
    /// <summary>
    /// Input DTO of Authentication/SendResetCode: the user name and how the confirmation code is sent (ResetCodeChannels.Sms or
    /// ResetCodeChannels.Email, the legacy ConfirmationMode).
    /// </summary>
    public class SendResetCodeDTO: AccountUserNameDTO
    {
        /// <summary>
        /// Gets or sets the channel: "Sms" or "Email".
        /// </summary>
        public string Channel { get; set; } = string.Empty;
    }
}
