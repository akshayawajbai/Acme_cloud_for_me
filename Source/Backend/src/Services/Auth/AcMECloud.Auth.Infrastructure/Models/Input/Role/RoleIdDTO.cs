namespace AcMECloud.Auth.Infrastructure.Models.Input.Role
{
    /// <summary>
    /// The identifier of one role: the query of Role/GetRoleById, Role/DeleteRole and UserRights/GetRightsByRole.
    /// </summary>
    public class RoleIdDTO
    {
        /// <summary>
        /// Gets or sets user_role.USERROLE_ID.
        /// </summary>
        public int RoleId { get; set; }
    }
}
