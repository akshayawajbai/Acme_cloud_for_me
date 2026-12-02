namespace AcMECloud.Auth.Infrastructure.Models.Output.UserRights
{
    /// <summary>
    /// An active access right of a menu entry (acme_menu_right, ADR-016): what a role can be given on that page.
    /// </summary>
    public class MenuRightResult
    {
        /// <summary>Gets or sets acme_menu_right.MENU_RIGHT_ID.</summary>
        public int MenuRightId { get; set; }

        /// <summary>Gets or sets acme_menu_right.MENU_ID, the menu entry the right belongs to.</summary>
        public int MenuId { get; set; }

        /// <summary>Gets or sets acme_menu_right.RIGHT_CODE (View, Add, Edit, Status, ResetPassword, Delete, Save, ...).</summary>
        public string RightCode { get; set; } = string.Empty;

        /// <summary>Gets or sets acme_menu_right.TITLE, the name shown.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets acme_menu_right.SORT_ORDER.</summary>
        public int SortOrder { get; set; }
    }
}
