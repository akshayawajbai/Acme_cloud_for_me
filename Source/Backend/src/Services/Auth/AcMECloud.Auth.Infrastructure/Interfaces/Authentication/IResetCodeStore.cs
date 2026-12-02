namespace AcMECloud.Auth.Infrastructure.Interfaces.Authentication
{
    /// <summary>
    /// Holds the forgot-password confirmation code of a user between the steps of Forgot Password, the way the legacy page kept it in the
    /// session (Session["SecurityCode"]). Keyed by user_info.USER_ID, never by the typed user name, so every spelling MySQL treats as the same
    /// user name shares one code. Process memory, one Auth instance (like ISsoCodeStore); no table is added to admin_portal.
    /// </summary>
    public interface IResetCodeStore
    {
        #region GET Methods

        /// <summary>
        /// Reads the code held for a user.
        /// </summary>
        /// <remarks>
        /// Purpose: Compare a typed code with the one sent.
        /// Response Details: The grant, or null when none is held or it expired.
        /// </remarks>
        /// <param name="userId">The user the code was sent to (user_info.USER_ID).</param>
        /// <returns>The grant, or null.</returns>
        ResetCodeGrant? Get(int userId);

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Holds a new code for a user, replacing any earlier one (the legacy page replaced the session value on every send).
        /// </summary>
        /// <remarks>
        /// Purpose: Keep the code that was just sent.
        /// Response Details: None.
        /// </remarks>
        /// <param name="userId">The user the code was sent to.</param>
        /// <param name="grant">The code, unverified, and its expiry.</param>
        void Save(int userId, ResetCodeGrant grant);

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
        void Remove(int userId);

        #endregion DELETE Methods
    }
}
