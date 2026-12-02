namespace AcMECloud.Core.Extension
{
    /// <summary>
    /// Batched Serilog sink that writes log events to one MySQL table of the audit database (AcmeCloud_AuditLog) through Dapper on a
    /// MySqlConnector connection. The table is created on the first batch when it does not exist (CREATE TABLE IF NOT EXISTS) with the
    /// standard columns id, message, level, timestamp (DATETIME(6), UTC) and exception, followed by the extra columns given, each filled
    /// from a Serilog event property. Serilog runs the sink on a background worker, retries a failed batch and reports failures through
    /// SelfLog, so a database outage never reaches a request.
    /// </summary>
    public sealed class MySqlLogSink: IBatchedLogEventSink
    {
        /// <summary>The longest identifier MySQL accepts for a table or column name.</summary>
        public const int MaxIdentifierLength = 64;

        /// <summary>Length of the level column; the longest Serilog level name (Information) is 11 characters.</summary>
        public const int LevelColumnLength = 16;

        private const int CommandTimeoutSeconds = 30;

        private readonly string _connectionString;
        private readonly IReadOnlyList<MySqlLogColumn> _additionalColumns;
        private bool _tableReady;

        /// <summary>
        /// Creates a sink for one table.
        /// </summary>
        /// <param name="connectionString">MySQL connection string of the audit database (ConnectionStrings:AuditLogDB).</param>
        /// <param name="tableName">Table name: lower case snake_case (for example masters_audit_log).</param>
        /// <param name="additionalColumns">Extra columns after the standard ones, each filled from a Serilog event property.</param>
        /// <exception cref="ArgumentException">The connection string is blank, or a name is not a lower case snake_case identifier.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="additionalColumns"/> is null.</exception>
        public MySqlLogSink(string connectionString, string tableName, IReadOnlyList<MySqlLogColumn> additionalColumns)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            ThrowIfNotSnakeCase(tableName, nameof(tableName));
            ArgumentNullException.ThrowIfNull(additionalColumns);

            _connectionString = connectionString;
            _additionalColumns = additionalColumns;
            TableName = tableName;
            CreateTableSql = BuildCreateTableSql(tableName, additionalColumns);
            InsertSql = BuildInsertSql(tableName, additionalColumns);
        }

        /// <summary>
        /// The table this sink writes to.
        /// </summary>
        public string TableName { get; }

        /// <summary>
        /// The CREATE TABLE IF NOT EXISTS statement run before the first batch.
        /// </summary>
        public string CreateTableSql { get; }

        /// <summary>
        /// The INSERT statement run once per event; its parameters are named after the columns (@message, @user_id, ...).
        /// </summary>
        public string InsertSql { get; }

        /// <summary>
        /// Throws when a name is not a lower case snake_case MySQL identifier: a letter, then letters, digits or underscores, at most 64 characters.
        /// The table and column names are written into the SQL text, so only these names are accepted.
        /// </summary>
        /// <param name="name">The table or column name.</param>
        /// <param name="parameterName">Name of the argument, for the exception.</param>
        /// <exception cref="ArgumentException">The name is blank or not a lower case snake_case identifier.</exception>
        public static void ThrowIfNotSnakeCase(string name, string parameterName)
        {
            bool valid = !string.IsNullOrEmpty(name)
                && name.Length <= MaxIdentifierLength
                && char.IsAsciiLetterLower(name[0])
                && name.All(character => char.IsAsciiLetterLower(character) || char.IsAsciiDigit(character) || character == '_');
            if (!valid)
            {
                throw new ArgumentException(ExceptionMessages.LogIdentifierInvalid.Replace("{0}", name, StringComparison.Ordinal), parameterName);
            }
        }

        /// <summary>
        /// Builds the parameters of one row: the standard columns from the event and each extra column from its property
        /// (null when the event does not carry it), cut to the column length.
        /// </summary>
        /// <param name="logEvent">The event to store.</param>
        /// <returns>The parameters for <see cref="InsertSql"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="logEvent"/> is null.</exception>
        public DynamicParameters BuildRow(LogEvent logEvent)
        {
            ArgumentNullException.ThrowIfNull(logEvent);

            var row = new DynamicParameters();
            row.Add("message", logEvent.RenderMessage(CultureInfo.InvariantCulture), DbType.String);
            row.Add("level", logEvent.Level.ToString(), DbType.String);
            row.Add("timestamp", logEvent.Timestamp.UtcDateTime, DbType.DateTime);
            row.Add("exception", logEvent.Exception?.ToString(), DbType.String);
            foreach (var column in _additionalColumns)
            {
                string? value = logEvent.Properties.TryGetValue(column.PropertyName, out var property) ? RenderValue(property) : null;
                if (value is not null && column.MaxLength is int length && value.Length > length)
                {
                    value = value[..length];
                }

                row.Add(column.ColumnName, value, DbType.String);
            }

            return row;
        }

        /// <summary>
        /// Writes a batch of events: creates the table on the first batch, then inserts every event in one transaction.
        /// </summary>
        /// <param name="batch">The events to write.</param>
        /// <returns>A task that completes when the batch is stored.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="batch"/> is null.</exception>
        public async Task EmitBatchAsync(IReadOnlyCollection<LogEvent> batch)
        {
            ArgumentNullException.ThrowIfNull(batch);

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            if (!_tableReady)
            {
                await connection.ExecuteAsync(CreateTableSql, commandTimeout: CommandTimeoutSeconds);
                _tableReady = true;
            }

            await using var transaction = await connection.BeginTransactionAsync();
            await connection.ExecuteAsync(InsertSql, batch.Select(BuildRow), transaction, CommandTimeoutSeconds);
            await transaction.CommitAsync();
        }

        /// <summary>
        /// Called when a batching period ends with no event; nothing to write.
        /// </summary>
        /// <returns>A completed task.</returns>
        public Task OnEmptyBatchAsync()
        {
            return Task.CompletedTask;
        }

        private static string? RenderValue(LogEventPropertyValue property)
        {
            return property is ScalarValue scalar
                ? Convert.ToString(scalar.Value, CultureInfo.InvariantCulture)
                : property.ToString(null, CultureInfo.InvariantCulture);
        }

        private static string BuildCreateTableSql(string tableName, IReadOnlyList<MySqlLogColumn> additionalColumns)
        {
            var sql = new StringBuilder();
            sql.Append(CultureInfo.InvariantCulture, $"CREATE TABLE IF NOT EXISTS `{tableName}` (")
                .Append("`id` BIGINT NOT NULL AUTO_INCREMENT, ")
                .Append("`message` LONGTEXT NULL, ")
                .Append(CultureInfo.InvariantCulture, $"`level` VARCHAR({LevelColumnLength}) NULL, ")
                .Append("`timestamp` DATETIME(6) NOT NULL, ")
                .Append("`exception` LONGTEXT NULL, ");
            foreach (var column in additionalColumns)
            {
                sql.Append(CultureInfo.InvariantCulture, $"`{column.ColumnName}` {column.SqlType} NULL, ");
            }

            sql.Append(CultureInfo.InvariantCulture, $"PRIMARY KEY (`id`), KEY `ix_{tableName}_timestamp` (`timestamp`)")
                .Append(") ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci");
            return sql.ToString();
        }

        private static string BuildInsertSql(string tableName, IReadOnlyList<MySqlLogColumn> additionalColumns)
        {
            string[] columns = ["message", "level", "timestamp", "exception", .. additionalColumns.Select(column => column.ColumnName)];
            string columnList = string.Join(", ", columns.Select(column => $"`{column}`"));
            string valueList = string.Join(", ", columns.Select(column => $"@{column}"));
            return $"INSERT INTO `{tableName}` ({columnList}) VALUES ({valueList})";
        }
    }
}
