namespace AcMECloud.Auth.Infrastructure.Models.Output.Role
{
    /// <summary>
    /// A row of the existing role queries under their existing column names: USERROLE_ID with USERROLE (UserRole.Fetch, UserRole.FetchRole,
    /// Rights.FetchRoleType) or with the alias Name (UserRole.FetchAll). Read by the repositories only; the API answers RoleResult.
    /// </summary>
    public class UserRoleRowResult
    {
        /// <summary>Gets or sets user_role.USERROLE_ID.</summary>
        public int UserRoleId { get; set; }

        /// <summary>Gets or sets user_role.USERROLE; null for the query that names it Name.</summary>
        public string? UserRole { get; set; }

        /// <summary>Gets or sets user_role.USERROLE under the alias Name (UserRole.FetchAll); null for the other queries.</summary>
        public string? Name { get; set; }
    }
}
