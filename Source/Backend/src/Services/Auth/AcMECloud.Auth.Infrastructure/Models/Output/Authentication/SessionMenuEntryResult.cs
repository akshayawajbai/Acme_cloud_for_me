namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// One entry of the menu sent with a session (the portals' MenuEntry): a feature of the role with its right. An empty menu makes a portal
    /// show its own static menu, trimmed with the session rights, which is what the portal sign-in sends (the legacy menu is a static sitemap).
    /// </summary>
    public class SessionMenuEntryResult
    {
        /// <summary>
        /// Gets or sets the identifier of the feature.
        /// </summary>
        public int FeatureId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the parent entry, or null for a top entry.
        /// </summary>
        public int? ParentId { get; set; }

        /// <summary>
        /// Gets or sets the title shown in the menu.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the kind: 0 section header, 1 top item, 2 child of a group.
        /// </summary>
        public int Kind { get; set; }

        /// <summary>
        /// Gets or sets the route of the page, or null for a header or a group.
        /// </summary>
        public string? RoutePath { get; set; }

        /// <summary>
        /// Gets or sets the icon name, or null for none.
        /// </summary>
        public string? Icon { get; set; }

        /// <summary>
        /// Gets or sets the position among the entries of the same parent.
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// Gets or sets the right of the role: 1 Read/Write, 2 Read Only.
        /// </summary>
        public int AccessRight { get; set; }
    }
}
