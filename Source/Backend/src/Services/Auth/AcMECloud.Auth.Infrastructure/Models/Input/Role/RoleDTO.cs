namespace AcMECloud.Auth.Infrastructure.Models.Input.Role
{
    /// <summary>
    /// Body of Role/SaveRole (legacy RoleAdd.aspx, new role): the role name.
    /// </summary>
    public class RoleDTO
    {
        /// <summary>
        /// Gets or sets user_role.USERROLE, the role name.
        /// </summary>
        public string RoleName { get; set; } = string.Empty;
    }
}
