namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// What a one-time SSO code stands for while it waits in the code store (ISsoCodeStore): the signed-in user, the portal the code was issued
    /// for and its expiry. A grant can be claimed once only (<see cref="TryClaim"/>), so two exchanges of the same code never both succeed.
    /// </summary>
    public class SsoCodeGrant
    {
        private int _claimed;

        /// <summary>
        /// Gets or sets the user the code was issued to.
        /// </summary>
        public SignInUserResult User { get; set; } = new SignInUserResult();

        /// <summary>
        /// Gets or sets the portal the code was issued for.
        /// </summary>
        public string Portal { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the UTC time after which the code is refused.
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Marks the grant as used, atomically.
        /// </summary>
        /// <returns>True for the first caller only; false when the grant was already claimed.</returns>
        public bool TryClaim()
        {
            return Interlocked.Exchange(ref _claimed, 1) == 0;
        }
    }
}
