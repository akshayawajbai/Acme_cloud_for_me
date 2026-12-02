namespace AcMECloud.Auth.Infrastructure.Repositories.Authentication
{
    /// <summary>
    /// IResetCodeStore in process memory (IMemoryCache), keyed by user_info.USER_ID, each entry expiring at its ResetCodeGrant.ExpiresAt.
    /// One Auth instance, like MemorySsoCodeStore: a restart forgets the codes, as the legacy in-process session did.
    /// </summary>
    /// <param name="cache">The process memory cache.</param>
    public class MemoryResetCodeStore(IMemoryCache cache): IResetCodeStore
    {
        /// <summary>Prefix of the cache keys, so they never collide with other entries of the shared memory cache.</summary>
        private const string KeyPrefix = "auth:reset-code:";

        #region GET Methods

        /// <summary>
        /// Reads the code held for a user.
        /// </summary>
        /// <remarks>
        /// Purpose: Compare a typed code with the one sent.
        /// Business Logic: An expired entry is gone from the cache.
        /// Response Details: The grant, or null.
        /// </remarks>
        /// <param name="userId">The user the code was sent to (user_info.USER_ID).</param>
        /// <returns>The grant, or null.</returns>
        public ResetCodeGrant? Get(int userId)
        {
            return cache.TryGetValue(KeyPrefix + userId.ToString(CultureInfo.InvariantCulture), out ResetCodeGrant? grant) ? grant : null;
        }

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Holds a new code for a user, replacing any earlier one.
        /// </summary>
        /// <remarks>
        /// Purpose: Keep the code that was just sent (the legacy page replaced Session["SecurityCode"] on every send).
        /// Business Logic: The entry expires at grant.ExpiresAt (UTC).
        /// Response Details: None.
        /// </remarks>
        /// <param name="userId">The user the code was sent to.</param>
        /// <param name="grant">The code, unverified, and its expiry.</param>
        public void Save(int userId, ResetCodeGrant grant)
        {
            ArgumentNullException.ThrowIfNull(grant);
            cache.Set(KeyPrefix + userId.ToString(CultureInfo.InvariantCulture), grant, new DateTimeOffset(DateTime.SpecifyKind(grant.ExpiresAt, DateTimeKind.Utc)));
        }

        #endregion POST Methods

        #region DELETE Methods

        /// <summary>
        /// Forgets the code of a user.
        /// </summary>
        /// <remarks>
        /// Purpose: End the forgot-password flow once the password was reset.
        /// Response Details: None.
        /// </remarks>
        /// <param name="userId">The user.</param>
        public void Remove(int userId)
        {
            cache.Remove(KeyPrefix + userId.ToString(CultureInfo.InvariantCulture));
        }

        #endregion DELETE Methods
    }
}
