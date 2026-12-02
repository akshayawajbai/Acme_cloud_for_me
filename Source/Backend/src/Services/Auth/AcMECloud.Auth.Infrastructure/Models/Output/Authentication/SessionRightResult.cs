namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// One right a role holds, sent with the session: the menu code (acme_menu.MENU_CODE) as ModuleCode and the right code
    /// (acme_menu_right.RIGHT_CODE) as ActivityCode (ADR-016; the property names stay those of the session contract).
    /// </summary>
    public class SessionRightResult
    {
        /// <summary>
        /// Gets or sets the menu code (acme_menu.MENU_CODE), for example "User.Users".
        /// </summary>
        public string ModuleCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the right code (acme_menu_right.RIGHT_CODE), for example "Add".
        /// </summary>
        public string ActivityCode { get; set; } = string.Empty;
    }
}
