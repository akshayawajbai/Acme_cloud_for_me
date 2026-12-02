namespace AcMECloud.Auth.Infrastructure.Models.Output.UserRights
{
    /// <summary>
    /// The User Rights tree (UserRights/GetMenuRights): the active menu entries of the admin portal and their active rights.
    /// </summary>
    public class MenuRightsResult
    {
        /// <summary>Gets or sets the menu entries, top-level menus and submenus, in their order.</summary>
        public List<MenuNodeResult> Menus { get; set; } = [];

        /// <summary>Gets or sets the rights of the menu entries, in their order.</summary>
        public List<MenuRightResult> Rights { get; set; } = [];
    }
}
