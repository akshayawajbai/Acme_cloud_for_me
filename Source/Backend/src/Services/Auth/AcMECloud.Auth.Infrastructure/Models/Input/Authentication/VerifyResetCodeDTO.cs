namespace AcMECloud.Auth.Infrastructure.Models.Input.Authentication
{
    /// <summary>
    /// Input DTO of Authentication/VerifyResetCode: the user name and the 4-digit confirmation code that was sent.
    /// </summary>
    public class VerifyResetCodeDTO: AccountUserNameDTO
    {
        /// <summary>
        /// Gets or sets the confirmation code as typed.
        /// </summary>
        public string Code { get; set; } = string.Empty;
    }
}
