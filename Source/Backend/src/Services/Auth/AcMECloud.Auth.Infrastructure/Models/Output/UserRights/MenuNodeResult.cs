namespace AcMECloud.Auth.Infrastructure.Models.Output.UserRights
{
    /// <summary>
    /// An active menu entry of the User Rights tree (acme_menu, ADR-016): a module (a top-level entry without a route), a top-level page (Home) or
    /// a page under a module (a sub module).
    /// </summary>
    public class MenuNodeResult
    {
        /// <summary>Gets or sets acme_menu.MENU_ID.</summary>
        public int MenuId { get; set; }

        /// <summary>Gets or sets acme_menu.PARENT_MENU_ID; null for a top-level menu.</summary>
        public int? ParentMenuId { get; set; }

        /// <summary>Gets or sets acme_menu.MENU_CODE, the code the API right checks name (for example "User.Users").</summary>
        public string MenuCode { get; set; } = string.Empty;

        /// <summary>Gets or sets acme_menu.TITLE, the name shown.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets acme_menu.ICON, an icon name the frontend knows; null when the entry has none.</summary>
        public string? Icon { get; set; }

        /// <summary>Gets or sets acme_menu.ROUTE_PATH: a page has one; a module (a top-level entry that only groups pages) has none.</summary>
        public string? RoutePath { get; set; }

        /// <summary>Gets or sets acme_menu.SORT_ORDER.</summary>
        public int SortOrder { get; set; }
    }
}
