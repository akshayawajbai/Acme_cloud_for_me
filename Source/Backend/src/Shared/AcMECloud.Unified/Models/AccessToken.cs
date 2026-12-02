namespace AcMECloud.Unified.Models
{
    /// <summary>
    /// A signed access token issued to a signed-in user and the UTC time it expires (see <c>IAccessTokenGenerator</c>).
    /// </summary>
    public class AccessToken
    {
        /// <summary>
        /// Gets or sets the compact serialized JWT that the client sends as the bearer token.
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the UTC time at which the token stops being accepted.
        /// </summary>
        public DateTime ExpiresAt { get; set; }
    }
}
