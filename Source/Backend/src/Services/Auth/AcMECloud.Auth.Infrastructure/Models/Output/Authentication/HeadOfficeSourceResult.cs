namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// The outcome of resolving a head office for a sign-in or a head-office session (ADR-020): whether it may be used and, when it may, its
    /// name and the user source bound to its own database.
    /// </summary>
    public class HeadOfficeSourceResult
    {
        /// <summary>Gets or sets the outcome.</summary>
        public HeadOfficeSourceState State { get; set; }

        /// <summary>Gets or sets the head-office code that was resolved (lower case, as the legacy stores it in the session).</summary>
        public string HeadOfficeCode { get; set; } = string.Empty;

        /// <summary>Gets or sets head_office.HEAD_OFFICE_NAME (set when the head office is registered).</summary>
        public string HeadOfficeName { get; set; } = string.Empty;

        /// <summary>Gets or sets the user source on the head office's database; set only when State is Ready.</summary>
        public ISignInUserSource? Source { get; set; }
    }
}
