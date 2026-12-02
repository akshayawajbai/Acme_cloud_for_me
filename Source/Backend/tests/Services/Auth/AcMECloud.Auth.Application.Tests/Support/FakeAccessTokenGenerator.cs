namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Hand-written IAccessTokenGenerator for the service tests: records the user each token is made for and returns a fixed token.
    /// </summary>
    public sealed class FakeAccessTokenGenerator: IAccessTokenGenerator
    {
        /// <summary>The token text every call returns.</summary>
        public const string TokenText = "test-token";

        /// <summary>Gets the users tokens were made for, in call order.</summary>
        public List<UserDetails> Users { get; } = [];

        /// <summary>Gets or sets the expiry every token carries.</summary>
        public DateTime ExpiresAt { get; set; } = new DateTime(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>
        /// Records the user and returns the fixed token.
        /// </summary>
        /// <param name="user">The user the token is for.</param>
        /// <returns>The fixed token and <see cref="ExpiresAt"/>.</returns>
        public AccessToken CreateAccessToken(UserDetails user)
        {
            Users.Add(user);
            return new AccessToken { Token = TokenText, ExpiresAt = ExpiresAt };
        }
    }
}
