namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// A forgot-password confirmation code held by IResetCodeStore for one user (the legacy page kept it in the session): the code, whether it
    /// was verified, when it expires, and a one-time claim so a verified code resets the password once.
    /// </summary>
    public class ResetCodeGrant
    {
        /// <summary>1 once the grant was claimed by a password reset.</summary>
        private int _claimed;

        /// <summary>The number of wrong codes typed for this grant.</summary>
        private int _failedAttempts;

        /// <summary>Gets or sets the 4-digit code that was sent.</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether VerifyResetCode accepted the code.</summary>
        public bool Verified { get; set; }

        /// <summary>Gets or sets the UTC time the code expires.</summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Claims the grant for one password reset; atomic, so two resets sent at the same time with one code cannot both succeed.
        /// </summary>
        /// <returns>True for the first caller only.</returns>
        public bool TryClaim()
        {
            return Interlocked.Exchange(ref _claimed, 1) == 0;
        }

        /// <summary>
        /// Counts one wrong code typed for this grant; atomic, so parallel guesses are all counted.
        /// </summary>
        /// <returns>The number of wrong codes so far, this one included.</returns>
        public int RegisterFailedAttempt()
        {
            return Interlocked.Increment(ref _failedAttempts);
        }
    }
}
