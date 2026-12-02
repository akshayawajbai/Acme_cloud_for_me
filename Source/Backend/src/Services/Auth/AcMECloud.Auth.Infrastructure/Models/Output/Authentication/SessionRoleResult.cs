namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// A role the signed-in user holds and can switch to (the "roles" list of a session), and the base of the session user.
    /// </summary>
    public class SessionRoleResult
    {
        /// <summary>
        /// Gets or sets the identifier of the role.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the name of the role.
        /// </summary>
        public string RoleName { get; set; } = string.Empty;
    }
}
