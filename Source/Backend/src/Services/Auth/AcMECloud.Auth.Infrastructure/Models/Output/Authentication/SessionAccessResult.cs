namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// The signed-in user's current access (Authentication/GetMyAccess): the menu and the rights of the session's role, read again from the
    /// database, so a change made on the User Rights page reaches the user without a new sign-in. The same parts as in SessionResult.
    /// </summary>
    public class SessionAccessResult
    {
        /// <summary>
        /// Gets or sets the menu the role may see (acme_menu, by access level).
        /// </summary>
        public List<SessionMenuEntryResult> Menu { get; set; } = [];

        /// <summary>
        /// Gets or sets a value indicating whether the role holds every right (the Admin role).
        /// </summary>
        public bool AllRights { get; set; }

        /// <summary>
        /// Gets or sets the rights the role holds: View for every page it may open, and each allowed activity.
        /// </summary>
        public List<SessionRightResult> Rights { get; set; } = [];
    }
}
