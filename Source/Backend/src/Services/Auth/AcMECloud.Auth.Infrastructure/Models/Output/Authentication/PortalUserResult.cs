namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// A row of the existing user queries (QueryText.UserAuthenticate, QueryText.UserFetch): the columns the session needs, under their existing
    /// names (Dapper maps USER_ID to UserId, FIRSTNAME to FirstName, EMAIL_ID to EmailId, USERROLE to UserRole). The PASSWORD column the
    /// queries select is deliberately not a property, so it never leaves the database call.
    /// </summary>
    public class PortalUserResult
    {
        /// <summary>Gets or sets user_info.USER_ID.</summary>
        public int UserId { get; set; }

        /// <summary>Gets or sets user_info.USER_NAME.</summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>Gets or sets user_info.FIRSTNAME.</summary>
        public string? FirstName { get; set; }

        /// <summary>Gets or sets user_info.LASTNAME.</summary>
        public string? LastName { get; set; }

        /// <summary>Gets or sets user_info.EMAIL_ID.</summary>
        public string? EmailId { get; set; }

        /// <summary>Gets or sets user_info.ROLE_ID.</summary>
        public int RoleId { get; set; }

        /// <summary>Gets or sets user_role.USERROLE, the name of the role.</summary>
        public string? UserRole { get; set; }

        /// <summary>Gets or sets user_info.PASSWORD_STATUS (0 must change the password, 1 password set by the user); null when not read.</summary>
        public int? PasswordStatus { get; set; }

        /// <summary>Gets or sets user_info.STATUS (1 active, 0 inactive); null when the query does not read it.</summary>
        public int? Status { get; set; }

        /// <summary>Gets or sets user_info.HEAD_OFFICE_CODE; null when empty.</summary>
        public string? HeadOfficeCode { get; set; }

        /// <summary>Gets or sets user_info.BRANCH_CODE; null when empty.</summary>
        public string? BranchCode { get; set; }
    }
}
