namespace AcMECloud.Unified.HeadOffice
{
    /// <summary>
    /// The server and account of the head-office databases (ADR-020), section HeadOfficeDatabase. The values come only from user secrets
    /// (Development) or environment variables (Pilot, Staging, Live); committed settings hold placeholders. The database name is never here:
    /// it is admin_portal.head_office.DB_NAME of the signed-in head office. head_office.HOST_NAME, USERNAME and PASSWORD are never used.
    /// </summary>
    public class HeadOfficeDatabaseSetting
    {
        /// <summary>Name of the configuration section.</summary>
        public const string SectionName = "HeadOfficeDatabase";

        /// <summary>Gets or sets the MySQL server host of the head-office databases.</summary>
        public string Server { get; set; } = string.Empty;

        /// <summary>Gets or sets the MySQL port (3306 when not set).</summary>
        public int Port { get; set; } = 3306;

        /// <summary>Gets or sets the dedicated head-office account (least privilege; never root, HO-Q18).</summary>
        public string User { get; set; } = string.Empty;

        /// <summary>Gets or sets the password of the head-office account.</summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>Gets or sets the MySqlConnector SslMode name (None, Preferred, Required, VerifyCA, VerifyFull); Required when not set.</summary>
        public string SslMode { get; set; } = "Required";

        /// <summary>
        /// Gets a value indicating whether the server, the account and the password are set; a committed placeholder (a value starting with
        /// "&lt;", such as &lt;set-locally&gt;) counts as not set, so the head-office sign-in answers "not available" instead of trying to connect.
        /// </summary>
        public bool IsConfigured => Port > 0
            && !string.IsNullOrWhiteSpace(Server) && !Server.StartsWith('<')
            && !string.IsNullOrWhiteSpace(User) && !User.StartsWith('<')
            && !string.IsNullOrWhiteSpace(Password) && !Password.StartsWith('<');
    }
}
