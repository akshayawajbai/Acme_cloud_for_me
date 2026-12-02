namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// One entry of the head-office menu a head office sees after the legacy per-code rules (QueryText.HeadOfficeMenuFetch, ADR-022), before the
    /// role's rights are applied.
    /// </summary>
    public class HeadOfficeMenuRowResult
    {
        /// <summary>Gets or sets acme_menu.MENU_ID.</summary>
        public int MenuId { get; set; }

        /// <summary>Gets or sets acme_menu.PARENT_MENU_ID: null for a top-level entry.</summary>
        public int? ParentMenuId { get; set; }

        /// <summary>Gets or sets acme_menu.MENU_CODE.</summary>
        public string MenuCode { get; set; } = string.Empty;

        /// <summary>Gets or sets acme_menu.TITLE.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets acme_menu.ROUTE_PATH: null for a folder (an entry that only groups others).</summary>
        public string? RoutePath { get; set; }

        /// <summary>Gets or sets acme_menu.ICON.</summary>
        public string? Icon { get; set; }

        /// <summary>Gets or sets acme_menu.SORT_ORDER (the legacy sitemap order within the parent).</summary>
        public int SortOrder { get; set; }

        /// <summary>Gets or sets acme_menu.LEGACY_MODULE_CODE: the legacy sitemap ModuleCode.</summary>
        public string? LegacyModuleCode { get; set; }

        /// <summary>Gets or sets acme_menu.LEGACY_ACTIVITY_CODE: the legacy sitemap ActivityCode (none for Home).</summary>
        public string? LegacyActivityCode { get; set; }

        /// <summary>Gets or sets the level of the entry: 1 for a top-level entry, up to 4.</summary>
        public int Depth { get; set; }
    }
}
