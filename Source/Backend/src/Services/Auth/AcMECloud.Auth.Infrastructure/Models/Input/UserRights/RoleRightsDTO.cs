namespace AcMECloud.Auth.Infrastructure.Models.Input.UserRights
{
    /// <summary>
    /// Body of UserRights/SaveRightsByRole (ADR-016, Module > Sub Module > Activity): the role, its access level on each module and page
    /// (acme_role_menu), and every activity it is allowed (acme_menu_right.MENU_RIGHT_ID). The lists replace the role's rights: a module or page
    /// left out is Deny, an activity left out is not allowed.
    /// </summary>
    public class RoleRightsDTO: RoleIdDTO
    {
        /// <summary>
        /// Gets or sets the access level of each module and page (a menu left out, or at level 0, is Deny).
        /// </summary>
        public List<RoleMenuAccessDTO> Menus { get; set; } = [];

        /// <summary>
        /// Gets or sets the identifiers of the activities the role is allowed (empty: none); each must belong to a page at Read/Write.
        /// </summary>
        public List<int> MenuRightIds { get; set; } = [];
    }
}
