namespace AcMECloud.Auth.Infrastructure.Interfaces.Authentication
{
    /// <summary>
    /// Keeps the one-time codes of the SSO hand-off between the sign-in (sso-login) and the exchange (a portal's /sso page). The implementation
    /// today is MemorySsoCodeStore (process memory, one Auth instance); a shared store is an open item once Auth runs on more than one instance.
    /// </summary>
    public interface ISsoCodeStore
    {
        #region POST Methods

        /// <summary>
        /// Stores a new code until its grant expires.
        /// </summary>
        /// <remarks>
        /// Purpose: Remember what a code stands for until it is exchanged.
        /// Request Flow: IAuthenticationService.SignInAsync() -> ISsoCodeStore.Save().
        /// Business Logic: Only a hash of the code is kept as the key, never the code itself.
        /// </remarks>
        /// <param name="code">The one-time code given to the browser.</param>
        /// <param name="grant">The user, the portal and the expiry.</param>
        void Save(string code, SsoCodeGrant grant);

        /// <summary>
        /// Takes a code out of the store; a code can be taken once.
        /// </summary>
        /// <remarks>
        /// Purpose: Single use of a code, also when two exchanges of the same code run at the same time.
        /// Request Flow: IAuthenticationService.ExchangeSsoCodeAsync() -> ISsoCodeStore.TryRedeem().
        /// Business Logic: The grant is claimed atomically and removed; the caller still checks the expiry and the portal.
        /// Response Details: The grant for the first caller; null for an unknown, used or evicted code.
        /// </remarks>
        /// <param name="code">The one-time code sent by the portal.</param>
        /// <returns>The grant, or null.</returns>
        SsoCodeGrant? TryRedeem(string code);

        #endregion POST Methods
    }
}
