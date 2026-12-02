namespace AcMECloud.Auth.Infrastructure.Interfaces.Authentication
{
    /// <summary>
    /// Resolves a head office for the sign-in and for a head-office session (ADR-020): the registered and activated head office of
    /// admin_portal.head_office, and a user source bound to its own database. The head-office code comes from the sign-in form, and after the
    /// sign-in only from the token; never another value of the request.
    /// </summary>
    public interface IHeadOfficeSignInSourceFactory
    {
        #region GET Methods

        /// <summary>
        /// Resolves a head office by its code.
        /// </summary>
        /// <param name="headOfficeCode">The head-office code (any case; resolved lower case, as the legacy).</param>
        /// <returns>The outcome; with the head office's name and user source when Ready.</returns>
        Task<HeadOfficeSourceResult> ForHeadOfficeAsync(string headOfficeCode);

        #endregion GET Methods
    }
}
