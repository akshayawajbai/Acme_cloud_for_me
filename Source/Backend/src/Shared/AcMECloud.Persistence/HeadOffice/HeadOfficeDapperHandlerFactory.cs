namespace AcMECloud.Persistence.HeadOffice
{
    /// <summary>
    /// Builds the connection of one head-office database (ADR-020) from the HeadOfficeDatabase settings and the head office's DB_NAME, with
    /// MySqlConnectionStringBuilder (nothing is concatenated), and hands out a <see cref="HeadOfficeDapperHandler"/> on it.
    /// </summary>
    /// <param name="configuration">Application configuration (passed to the handler's base).</param>
    /// <param name="options">The HeadOfficeDatabase settings (user secrets or environment).</param>
    public partial class HeadOfficeDapperHandlerFactory(IConfiguration configuration, IOptions<HeadOfficeDatabaseSetting> options): IHeadOfficeDapperHandlerFactory
    {
        /// <summary>
        /// Gets the pattern a head-office database name must match: a plain MySQL name of letters, digits and underscores, 1 to 64 characters.
        /// </summary>
        [GeneratedRegex("^[A-Za-z0-9_]{1,64}$", RegexOptions.CultureInvariant)]
        private static partial Regex DatabaseNamePattern { get; }

        /// <summary>
        /// Gets the database names that are never a head office's own database: AcMECloud's and the server's. A head_office row naming one of them
        /// is refused, so a wrong or tampered row can never make a head-office sign-in read admin_portal users (ADR-020: no fallback).
        /// </summary>
        public static IReadOnlySet<string> ReservedDatabaseNames { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "admin_portal", "AcmeCloud_SDB", "AcmeCloud_AuditLog", "mysql", "information_schema", "performance_schema", "sys" };

        /// <summary>
        /// Makes the Dapper handler of a head-office database, or answers null when it cannot be made.
        /// </summary>
        /// <remarks>
        /// Null when the settings are not configured (HeadOfficeDatabaseSetting.IsConfigured), when SslMode is None (an unencrypted connection
        /// carrying the head-office account is refused), or when the name fails DatabaseNamePattern or is one of ReservedDatabaseNames. Otherwise
        /// the connection is Server, Port, User and Password of the settings, Database = the name, SslMode from the settings (Required when the
        /// value is not a MySqlSslMode name), character set utf8mb4.
        /// </remarks>
        /// <param name="databaseName">The head office's DB_NAME.</param>
        /// <returns>The handler of that database, or null.</returns>
        public IDapperHandler? Create(string databaseName)
        {
            var settings = options.Value;
            var sslMode = Enum.TryParse(settings.SslMode, true, out MySqlSslMode parsed) ? parsed : MySqlSslMode.Required;
            if (!settings.IsConfigured || sslMode == MySqlSslMode.None || string.IsNullOrEmpty(databaseName) || !DatabaseNamePattern.IsMatch(databaseName) || ReservedDatabaseNames.Contains(databaseName))
            {
                return null;
            }

            var builder = new MySqlConnectionStringBuilder
            {
                Server = settings.Server,
                Port = (uint)settings.Port,
                UserID = settings.User,
                Password = settings.Password,
                Database = databaseName,
                SslMode = sslMode,
                CharacterSet = "utf8mb4"
            };
            return new HeadOfficeDapperHandler(configuration, builder.ConnectionString);
        }
    }
}
