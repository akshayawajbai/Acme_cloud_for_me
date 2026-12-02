namespace AcMECloud.Auth.Infrastructure.Models.Output.Role
{
    /// <summary>
    /// A role: its identifier and name (the role options of the user form and the roles of the User Rights tree).
    /// </summary>
    public class RoleResult
    {
        /// <summary>Gets or sets user_role.USERROLE_ID.</summary>
        public int RoleId { get; set; }

        /// <summary>Gets or sets user_role.USERROLE, the role name.</summary>
        public string RoleName { get; set; } = string.Empty;
    }
}
