namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// The session the Auth API issues to a portal (the answer of Authentication/ExchangeSsoCode and Authentication/SwitchRole): the access
    /// token, its expiry, the signed-in user, the user's roles and the menu of the role.
    /// </summary>
    public class SessionResult
    {
        /// <summary>
        /// Gets or sets the portal the session is for (Admin or HeadOffice; the same value as the token's Portal claim, ADR-021).
        /// </summary>
        public string Portal { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the signed JWT access token.
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the UTC time the token expires.
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Gets or sets the signed-in user with the role of the session.
        /// </summary>
        public SessionUserResult User { get; set; } = new SessionUserResult();

        /// <summary>
        /// Gets or sets the roles the user can switch to.
        /// </summary>
        public List<SessionRoleResult> Roles { get; set; } = [];

        /// <summary>
        /// Gets or sets the menu of the role; empty when the source sends none.
        /// </summary>
        public List<SessionMenuEntryResult> Menu { get; set; } = [];

        /// <summary>
        /// Gets or sets a value indicating whether the user must change the password before using the portal (legacy user_info.PASSWORD_STATUS = 0).
        /// </summary>
        public bool MustChangePassword { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the role holds every right (legacy role 1, Admin, which bypasses every rights check).
        /// </summary>
        public bool AllRights { get; set; }

        /// <summary>
        /// Gets or sets the menu rights the role holds (menu code and right code, ADR-016), used by the portal to show or hide actions; the
        /// server checks a right again on every guarded request.
        /// </summary>
        public List<SessionRightResult> Rights { get; set; } = [];
    }
}
