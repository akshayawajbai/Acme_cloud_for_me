namespace AcMECloud.Auth.Infrastructure.Models.Input.Authentication
{
    /// <summary>
    /// Input DTO of Authentication/SwitchRole: the role of the signed-in user that the new session is for.
    /// </summary>
    public class SwitchRoleDTO
    {
        /// <summary>
        /// Gets or sets the identifier of the role to switch to; it must be one of the signed-in user's roles.
        /// </summary>
        public int RoleId { get; set; }
    }
}
