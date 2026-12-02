namespace AcMECloud.Auth.Infrastructure.Constants
{
    /// <summary>
    /// The column names of the existing user list query (QueryText.UserFetchAll) exactly as the legacy query names them. One carries a space
    /// ("Contact No"), so Dapper cannot map the row by name; the repository reads the row by these names instead of changing the copied query.
    /// </summary>
    public static class UserListColumns
    {
        /// <summary>The legacy USER_ID column: the identifier and the status joined by a comma, for example "2,1".</summary>
        public const string UserIdAndStatus = "USER_ID";

        /// <summary>The first and last name joined by a space (NULL when LASTNAME is NULL, as the legacy CONCAT gives).</summary>
        public const string Name = "Name";

        /// <summary>user_info.USER_NAME.</summary>
        public const string UserName = "Username";

        /// <summary>user_role.USERROLE of the user's role.</summary>
        public const string Role = "Role";

        /// <summary>user_info.CONTACT_NO.</summary>
        public const string ContactNo = "Contact No";

        /// <summary>user_info.EMAIL_ID with ", " between several addresses.</summary>
        public const string Email = "Email";

        /// <summary>"Active" or "Inactive".</summary>
        public const string Status = "Status";

        /// <summary>The separator of the legacy USER_ID column and of a list of e-mail addresses (legacy Delimiter.Comma).</summary>
        public const char ListSeparator = ',';
    }
}
