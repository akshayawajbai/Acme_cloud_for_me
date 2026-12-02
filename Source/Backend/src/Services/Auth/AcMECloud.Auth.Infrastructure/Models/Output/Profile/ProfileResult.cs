namespace AcMECloud.Auth.Infrastructure.Models.Output.Profile
{
    /// <summary>
    /// A user as the existing query reads it (QueryText.UserFetch), with the fields the legacy profile page shows: the personal fields, and the
    /// role and the status as text (read only). Dapper maps the columns by name (FIRSTNAME to FirstName, EMAIL_ID to EmailId, USERROLE to
    /// UserRole, USERSTATUS to UserStatus). The PASSWORD column the query selects is deliberately not a property.
    /// </summary>
    public class ProfileResult
    {
        /// <summary>Gets or sets user_info.USER_NAME.</summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>Gets or sets user_info.FIRSTNAME.</summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>Gets or sets user_info.LASTNAME.</summary>
        public string? LastName { get; set; }

        /// <summary>Gets or sets user_info.ADDRESS.</summary>
        public string? Address { get; set; }

        /// <summary>Gets or sets user_info.COUNTRY_CODE.</summary>
        public string? CountryCode { get; set; }

        /// <summary>Gets or sets user_info.CONTACT_NO.</summary>
        public string ContactNo { get; set; } = string.Empty;

        /// <summary>Gets or sets user_info.EMAIL_ID.</summary>
        public string EmailId { get; set; } = string.Empty;

        /// <summary>Gets or sets user_info.NOTES.</summary>
        public string? Notes { get; set; }

        /// <summary>Gets or sets the name of the user's role (user_role.USERROLE).</summary>
        public string? UserRole { get; set; }

        /// <summary>Gets or sets the legacy status text: "Active" or "Inactive".</summary>
        public string UserStatus { get; set; } = string.Empty;
    }
}
