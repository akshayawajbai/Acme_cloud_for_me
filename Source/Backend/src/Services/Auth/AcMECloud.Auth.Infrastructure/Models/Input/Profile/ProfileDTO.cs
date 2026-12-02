namespace AcMECloud.Auth.Infrastructure.Models.Input.Profile
{
    /// <summary>
    /// The personal fields of a portal user: the body of Profile/UpdateMyProfile (legacy UserProfile.aspx) and the base of the user form inputs.
    /// The legacy pages write PLACE and CITY as NULL (their boxes are commented out), so they are not fields here.
    /// </summary>
    public class ProfileDTO
    {
        /// <summary>
        /// Gets or sets user_info.FIRSTNAME.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets user_info.LASTNAME.
        /// </summary>
        public string? LastName { get; set; }

        /// <summary>
        /// Gets or sets user_info.ADDRESS.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Gets or sets user_info.COUNTRY_CODE, the telephone country code of the mobile number (the legacy form shows 91 by default).
        /// </summary>
        public string? CountryCode { get; set; }

        /// <summary>
        /// Gets or sets user_info.CONTACT_NO, the mobile number.
        /// </summary>
        public string ContactNo { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets user_info.EMAIL_ID (stored lower-cased, as the legacy does).
        /// </summary>
        public string EmailId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets user_info.NOTES.
        /// </summary>
        public string? Notes { get; set; }
    }
}
