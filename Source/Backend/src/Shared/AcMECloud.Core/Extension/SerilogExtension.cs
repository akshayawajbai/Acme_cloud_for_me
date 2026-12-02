namespace AcMECloud.Core.Extension
{
    /// <summary>
    /// Configures Serilog for a host: console, a daily rolling file (serilogs/{name}_.log) and, when the audit database
    /// is reachable, the MySQL tables {name}_audit_log, {name}_error_logs, {name}_warning_logs and {name}_debug_logs of AcmeCloud_AuditLog
    /// ({name} in lower case, written by MySqlLogSink).
    /// </summary>
    public static class SerilogExtension
    {
        private const string ConsoleTemplate = "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}";
        private const int ConnectTimeoutSeconds = 3;
        private const int NameColumnLength = 256;

        /// <summary>
        /// Replaces the default logging with Serilog.
        /// </summary>
        /// <param name="hostBuilder">Host builder being configured.</param>
        /// <param name="contentRootPath">Content root; log files go to its serilogs folder.</param>
        /// <param name="connectionString">AuditLogDB connection string; null or blank disables the database sinks.</param>
        /// <param name="logName">Host name used for the file and table names (see Constant.LogName).</param>
        public static void AddSerilogConfiguration(this IHostBuilder hostBuilder, string contentRootPath, string? connectionString, string logName)
        {
            ArgumentNullException.ThrowIfNull(hostBuilder);
            ArgumentException.ThrowIfNullOrWhiteSpace(contentRootPath);
            ArgumentException.ThrowIfNullOrWhiteSpace(logName);

            var loggerConfig = new LoggerConfiguration()
                .Enrich.FromLogContext()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .WriteTo.Console(outputTemplate: ConsoleTemplate)
                .WriteTo.File(
                    path: Path.Combine(contentRootPath, "serilogs", $"{logName}_.log"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    shared: true);

            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                if (CanConnect(connectionString, out string reason))
                {
                    loggerConfig = AddMySqlSinks(loggerConfig, connectionString, logName);
                }
                else
                {
                    Console.WriteLine($"[Serilog] WARNING: audit database not reachable ({reason}); '{logName}' logs go to the console and file only.");
                }
            }

            Log.Logger = loggerConfig.CreateLogger();
            hostBuilder.UseSerilog();
        }

        private static bool CanConnect(string connectionString, out string reason)
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder(connectionString) { ConnectionTimeout = ConnectTimeoutSeconds };
                using var connection = new MySqlConnection(builder.ConnectionString);
                connection.Open();
                reason = string.Empty;
                return true;
            }
            catch (Exception exception) when (exception is MySqlException or ArgumentException or InvalidOperationException)
            {
                reason = exception.GetType().Name;
                return false;
            }
        }

        /// <summary>
        /// Builds the four MySQL sinks of a host: {name}_audit_log (events that carry ChangeData), {name}_error_logs, {name}_warning_logs
        /// and {name}_debug_logs, the table names in lower case.
        /// </summary>
        /// <param name="connectionString">AuditLogDB connection string.</param>
        /// <param name="logName">Host name (see Constant.LogName).</param>
        /// <returns>The sinks with the filter that selects their events.</returns>
        public static IReadOnlyList<(MySqlLogSink Sink, Func<LogEvent, bool> Filter)> CreateMySqlSinks(string connectionString, string logName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            ArgumentException.ThrowIfNullOrWhiteSpace(logName);

            MySqlLogColumn[] auditColumns =
            [
                new(LogColumn.UserId, LogProperty.UserId, NameColumnLength),
                new(LogColumn.ControllerName, LogProperty.ControllerName, NameColumnLength),
                new(LogColumn.ActionName, LogProperty.ActionName, NameColumnLength),
                new(LogColumn.ChangeData, LogProperty.ChangeData, null),
            ];
            MySqlLogColumn[] levelColumns =
            [
                new(LogColumn.UserId, LogProperty.UserId, NameColumnLength),
                new(LogColumn.ActionName, LogProperty.ActionName, NameColumnLength),
            ];
            string prefix = logName.ToLowerInvariant();

            return
            [
                (new MySqlLogSink(connectionString, $"{prefix}_audit_log", auditColumns), Matching.WithProperty(LogProperty.ChangeData)),
                (new MySqlLogSink(connectionString, $"{prefix}_error_logs", levelColumns), logEvent => logEvent.Level == LogEventLevel.Error),
                (new MySqlLogSink(connectionString, $"{prefix}_warning_logs", levelColumns), logEvent => logEvent.Level == LogEventLevel.Warning),
                (new MySqlLogSink(connectionString, $"{prefix}_debug_logs", levelColumns), logEvent => logEvent.Level == LogEventLevel.Debug),
            ];
        }

        private static LoggerConfiguration AddMySqlSinks(LoggerConfiguration loggerConfig, string connectionString, string logName)
        {
            foreach (var (sink, filter) in CreateMySqlSinks(connectionString, logName))
            {
                loggerConfig = loggerConfig.WriteTo.Logger(configuration => configuration
                    .Filter.ByIncludingOnly(filter)
                    .WriteTo.Sink(sink, new BatchingOptions()));
            }

            return loggerConfig;
        }
    }
}
