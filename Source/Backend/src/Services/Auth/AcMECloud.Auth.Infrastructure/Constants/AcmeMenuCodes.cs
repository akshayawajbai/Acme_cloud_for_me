namespace AcMECloud.Auth.Infrastructure.Constants
{
    /// <summary>
    /// Fixed values of AcMECloud's menu tables (ADR-016: acme_menu, acme_menu_right, acme_role_menu, acme_role_menu_right in admin_portal),
    /// shared by the repositories and the services.
    /// </summary>
    public static class AcmeMenuCodes
    {
        /// <summary>acme_menu.PORTAL of the admin portal (the value user_role.ACCESSIBILITY gives a portal role).</summary>
        public const int AdminPortal = 0;

        /// <summary>The right code of opening a page: held when the page's effective access level is Read Only or Read/Write.</summary>
        public const string ViewRightCode = "View";

        /// <summary>acme_role_menu.ACCESS_LEVEL Deny: the module or page is hidden (also the level of a menu without a row).</summary>
        public const int AccessDeny = 0;

        /// <summary>acme_role_menu.ACCESS_LEVEL Read Only: the page is shown, none of its activities is allowed (a page only, never a module).</summary>
        public const int AccessReadOnly = 1;

        /// <summary>acme_role_menu.ACCESS_LEVEL Read/Write: the module or page is shown, and the page's allowed activities apply.</summary>
        public const int AccessReadWrite = 2;

        /// <summary>acme_menu.PORTAL of the head-office menu (ADR-022): one menu for every head office.</summary>
        public const int HeadOfficePortal = 1;

        /// <summary>
        /// The legacy ACCESSIBILITY a head-office user's rights are read with (rights_activities.ACCESSIBILITY 0 Both, 1 Head Office, 2 Branch
        /// Office; the legacy HomeLoginMaster.LoadUserRights passes 1 for a head-office user).
        /// </summary>
        public const int HeadOfficeAccessibility = 1;

        /// <summary>The legacy rights_activities.TYPE of a page-level activity (0); 1 is a task-level activity.</summary>
        public const int LegacyPageRightType = 0;

        /// <summary>The legacy rights_activities.TYPE of a task-level activity (1).</summary>
        public const int LegacyTaskRightType = 1;

        /// <summary>The text the legacy rights query (Rights.FetchUserRightsForMenu) gives USER_RIGHTS for an allowed activity.</summary>
        public const string LegacyRightAllowed = "true";
    }
}
