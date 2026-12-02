namespace AcMECloud.Auth.Application.Contracts.Profile
{
    /// <summary>
    /// The signed-in user's own profile (legacy UserProfile.aspx, phase Admin 02). Signed in and active only; no right is needed.
    /// </summary>
    public interface IProfileService
    {
        #region GET Methods

        /// <summary>
        /// Reads the signed-in user's profile.
        /// </summary>
        /// <returns>The ResultArgs with the ProfileResult.</returns>
        Task<ResultArgs> GetMyProfileAsync();

        #endregion GET Methods

        #region PUT Methods

        /// <summary>
        /// Updates the signed-in user's profile.
        /// </summary>
        /// <param name="input">The profile fields.</param>
        /// <returns>The ResultArgs of the update.</returns>
        Task<ResultArgs> UpdateMyProfileAsync(ProfileDTO input);

        #endregion PUT Methods
    }
}
