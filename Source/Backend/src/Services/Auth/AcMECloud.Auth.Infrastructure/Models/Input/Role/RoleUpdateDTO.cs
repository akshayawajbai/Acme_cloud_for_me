namespace AcMECloud.Auth.Infrastructure.Models.Input.Role
{
    /// <summary>
    /// Body of Role/UpdateRole (legacy RoleAdd.aspx, existing role): the role and its new name.
    /// </summary>
    public class RoleUpdateDTO: RoleDTO
    {
        /// <summary>
        /// Gets or sets user_role.USERROLE_ID of the role to rename.
        /// </summary>
        public int RoleId { get; set; }
    }
}
