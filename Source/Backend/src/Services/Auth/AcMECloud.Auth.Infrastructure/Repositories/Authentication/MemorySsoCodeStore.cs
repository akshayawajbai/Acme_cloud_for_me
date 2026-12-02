namespace AcMECloud.Auth.Infrastructure.Repositories.Authentication
{
    /// <summary>
    /// In-memory implementation of ISsoCodeStore on IMemoryCache. Each code lives until its grant's expiry (two minutes, AuthenticationLimits);
    /// the cache key is the SHA-256 hash of the code, so the code itself is not kept. Codes are lost when the Auth API restarts and are not shared
    /// between instances: right for one Auth instance, an open item when Auth runs on several.
    /// </summary>
    /// <param name="cache">The process memory cache.</param>
    public class MemorySsoCodeStore(IMemoryCache cache): ISsoCodeStore
    {
        private const string KeyPrefix = "auth:sso-code:";

        #region POST Methods

        /// <summary>
        /// Stores a new code until its grant expires.
        /// </summary>
        /// <remarks>
        /// Purpose: Remember what a code stands for until it is exchanged.
        /// Request Flow: IAuthenticationService.SignInAsync() -> MemorySsoCodeStore.Save() -> IMemoryCache.
        /// Business Logic: The key is "auth:sso-code:" plus HashEncryption.Sha256Hex(code); the entry expires absolutely at grant.ExpiresAt.
        /// </remarks>
        /// <param name="code">The one-time code given to the browser.</param>
        /// <param name="grant">The user, the portal and the expiry.</param>
        public void Save(string code, SsoCodeGrant grant)
        {
            ArgumentException.ThrowIfNullOrEmpty(code);
            ArgumentNullException.ThrowIfNull(grant);

            cache.Set(KeyPrefix + HashEncryption.Sha256Hex(code), grant, new DateTimeOffset(DateTime.SpecifyKind(grant.ExpiresAt, DateTimeKind.Utc)));
        }

        /// <summary>
        /// Takes a code out of the store; a code can be taken once.
        /// </summary>
        /// <remarks>
        /// Purpose: Single use of a code, also when two exchanges of the same code run at the same time.
        /// Request Flow: IAuthenticationService.ExchangeSsoCodeAsync() -> MemorySsoCodeStore.TryRedeem() -> IMemoryCache.
        /// Business Logic: Looks the hash up, claims the grant with an atomic flag (only one caller wins) and removes the entry.
        /// Response Details: The grant for the first caller; null for an unknown, used or evicted code.
        /// </remarks>
        /// <param name="code">The one-time code sent by the portal.</param>
        /// <returns>The grant, or null.</returns>
        public SsoCodeGrant? TryRedeem(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return null;
            }

            string key = KeyPrefix + HashEncryption.Sha256Hex(code);
            if (!cache.TryGetValue(key, out SsoCodeGrant? grant) || grant is null || !grant.TryClaim())
            {
                return null;
            }

            cache.Remove(key);
            return grant;
        }

        #endregion POST Methods
    }
}
