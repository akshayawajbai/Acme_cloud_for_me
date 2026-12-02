namespace AcMECloud.Auth.Infrastructure.Models.Input.Authentication
{
    /// <summary>
    /// Input DTO of Authentication/SignIn, the fields of the legacy portal sign-in (hocode, username, password): the head-office code
    /// ("portal" for the admin portal), the user name and the password exactly as typed. The password is never logged, stored or returned.
    /// </summary>
    public class SignInDTO: AccountUserNameDTO
    {
        /// <summary>
        /// Gets or sets the head-office code as typed; the service lower-cases it, as the legacy sign-in does.
        /// </summary>
        public string HeadOfficeCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the password as typed (never trimmed).
        /// </summary>
        public string Password { get; set; } = string.Empty;
    }
}
