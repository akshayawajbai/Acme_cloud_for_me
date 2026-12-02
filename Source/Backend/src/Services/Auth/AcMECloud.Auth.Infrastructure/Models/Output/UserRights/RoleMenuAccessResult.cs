namespace AcMECloud.Auth.Infrastructure.Models.Output.UserRights
{
    /// <summary>
    /// One access level a role has (an acme_role_menu row, ADR-016): a module or page and its level (1 Read Only, 2 Read/Write; a menu without a
    /// row is Deny).
    /// </summary>
    public class RoleMenuAccessResult
    {
        /// <summary>Gets or sets acme_role_menu.MENU_ID.</summary>
        public int MenuId { get; set; }

        /// <summary>Gets or sets acme_role_menu.ACCESS_LEVEL: 0 Deny, 1 Read Only, 2 Read/Write.</summary>
        public int AccessLevel { get; set; }
    }
}
