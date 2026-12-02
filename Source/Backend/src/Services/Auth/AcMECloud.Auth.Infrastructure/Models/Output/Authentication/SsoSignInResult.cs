namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// The answer of Authentication/SignIn: the portal the user belongs to and a short-lived, one-time code that the portal exchanges for its session.
    /// </summary>
    public class SsoSignInResult
    {
        /// <summary>
        /// Gets or sets the portal: "Admin", "HeadOffice" or "BranchOffice".
        /// </summary>
        public string Portal { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the one-time code (URL safe).
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the UTC time after which the code is refused.
        /// </summary>
        public DateTime ExpiresAt { get; set; }
    }
}
