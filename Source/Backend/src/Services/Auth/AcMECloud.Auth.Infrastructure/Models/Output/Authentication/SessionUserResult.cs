namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// The signed-in user of a session ("user" of the ExchangeSsoCode and SwitchRole answers) with the role the session is for.
    /// The office is left out of the JSON when the user has none (the portals type it as optional).
    /// </summary>
    public class SessionUserResult: SessionRoleResult
    {
        /// <summary>
        /// Gets or sets the identifier of the user.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the office the user works for, or null when there is none.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the name of the office the user works for, or null when there is none.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? OrganizationName { get; set; }

        /// <summary>
        /// Gets or sets the code of the organization of a head-office session (the signed-in head office, ADR-021), or null for the admin portal.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? OrganizationCode { get; set; }

        /// <summary>
        /// Gets or sets the e-mail address.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        public string LastName { get; set; } = string.Empty;
    }
}
