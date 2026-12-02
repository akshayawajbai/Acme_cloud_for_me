namespace AcMECloud.Auth.Infrastructure.Models.Input.UserRights
{
    /// <summary>
    /// One access level of UserRights/SaveRightsByRole: a module or a page (acme_menu.MENU_ID) and the level the role is to have on it
    /// (acme_role_menu.ACCESS_LEVEL: 0 Deny, 1 Read Only for a page, 2 Read/Write).
    /// </summary>
    public class RoleMenuAccessDTO
    {
        /// <summary>Gets or sets the module or page (acme_menu.MENU_ID).</summary>
        public int MenuId { get; set; }

        /// <summary>Gets or sets the access level: 0 Deny, 1 Read Only (a page only), 2 Read/Write.</summary>
        public int AccessLevel { get; set; }
    }
}
