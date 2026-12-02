namespace AcMECloud.Auth.Infrastructure.Models.Output.UserRights
{
    /// <summary>
    /// The rights of a role on the admin portal for the User Rights page (ADR-016): its access level rows (a module or page left out is Deny) and
    /// the activities it is allowed.
    /// </summary>
    public class RoleRightsResult
    {
        /// <summary>Gets or sets the role's access levels (its acme_role_menu rows).</summary>
        public List<RoleMenuAccessResult> Menus { get; set; } = [];

        /// <summary>Gets or sets the identifiers of the activities the role is allowed (acme_role_menu_right.MENU_RIGHT_ID), ascending.</summary>
        public List<int> MenuRightIds { get; set; } = [];
    }
}
