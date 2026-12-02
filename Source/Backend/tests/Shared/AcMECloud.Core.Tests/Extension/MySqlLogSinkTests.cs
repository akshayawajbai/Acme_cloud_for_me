namespace AcMECloud.Core.Tests.Extension
{
    /// <summary>
    /// Tests for <see cref="MySqlLogSink"/> and <see cref="MySqlLogColumn"/>: the SQL the sink runs on the audit database (lower case
    /// snake_case names only), the row it builds from a log event, and the failure path when MySQL cannot be reached.
    /// </summary>
    public sealed class MySqlLogSinkTests
    {
        private const string ConnectionString = "Server=127.0.0.1;Port=1;Database=AcmeCloud_AuditLog;User=test;Password=test;Connection Timeout=2;";
        private const string TableName = "masters_audit_log";
        private const int UserIdLength = 5;

        private static readonly MySqlLogColumn[] _columns =
        [
            new(LogColumn.UserId, LogProperty.UserId, UserIdLength),
            new(LogColumn.ChangeData, LogProperty.ChangeData, null),
        ];

        /// <summary>
        /// Builds an information event at 10:30 (UTC+2) with a Name property and the given properties.
        /// </summary>
        private static LogEvent BuildEvent(params LogEventProperty[] properties)
        {
            var template = new MessageTemplateParser().Parse("Saved {Name}");
            LogEventProperty[] all = [new("Name", new ScalarValue("currency")), .. properties];
            return new LogEvent(new DateTimeOffset(2026, 11, 25, 10, 30, 0, TimeSpan.FromHours(2)), LogEventLevel.Information, null, template, all);
        }

        [Theory]
        [InlineData("Masters_audit_log")]
        [InlineData("masters audit")]
        [InlineData("1masters")]
        [InlineData("masters`; DROP TABLE x")]
        [InlineData("")]
        public void Constructor_TableNameNotSnakeCase_ThrowsArgumentException(string tableName)
        {
            Assert.Throws<ArgumentException>(() => new MySqlLogSink(ConnectionString, tableName, _columns));
        }

        [Fact]
        public void Constructor_TableNameLongerThanMySqlAllows_ThrowsArgumentException()
        {
            string tableName = new('a', MySqlLogSink.MaxIdentifierLength + 1);

            Assert.Throws<ArgumentException>(() => new MySqlLogSink(ConnectionString, tableName, _columns));
        }

        [Fact]
        public void Constructor_BlankConnectionString_ThrowsArgumentException()
        {
            Assert.ThrowsAny<ArgumentException>(() => new MySqlLogSink(" ", TableName, _columns));
        }

        [Fact]
        public void Column_NotSnakeCase_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new MySqlLogColumn("UserId", LogProperty.UserId, UserIdLength));
        }

        [Fact]
        public void Column_ZeroLength_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new MySqlLogColumn(LogColumn.UserId, LogProperty.UserId, 0));
        }

        [Fact]
        public void Column_SqlType_IsVarCharWithALengthAndLongTextWithout()
        {
            Assert.Equal("VARCHAR(5)", _columns[0].SqlType);
            Assert.Equal("LONGTEXT", _columns[1].SqlType);
        }

        [Fact]
        public void CreateTableSql_Sink_CreatesTheTableIfMissingWithTheStandardAndExtraColumns()
        {
            var sink = new MySqlLogSink(ConnectionString, TableName, _columns);

            Assert.StartsWith("CREATE TABLE IF NOT EXISTS `masters_audit_log` (", sink.CreateTableSql, StringComparison.Ordinal);
            Assert.Contains("`id` BIGINT NOT NULL AUTO_INCREMENT", sink.CreateTableSql, StringComparison.Ordinal);
            Assert.Contains("`timestamp` DATETIME(6) NOT NULL", sink.CreateTableSql, StringComparison.Ordinal);
            Assert.Contains("`user_id` VARCHAR(5) NULL", sink.CreateTableSql, StringComparison.Ordinal);
            Assert.Contains("`change_data` LONGTEXT NULL", sink.CreateTableSql, StringComparison.Ordinal);
            Assert.Contains("PRIMARY KEY (`id`)", sink.CreateTableSql, StringComparison.Ordinal);
            Assert.EndsWith("ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci", sink.CreateTableSql, StringComparison.Ordinal);
        }

        [Fact]
        public void InsertSql_Sink_NamesEveryColumnAndBindsAParameterOfTheSameName()
        {
            var sink = new MySqlLogSink(ConnectionString, TableName, _columns);

            Assert.Equal(
                "INSERT INTO `masters_audit_log` (`message`, `level`, `timestamp`, `exception`, `user_id`, `change_data`) VALUES (@message, @level, @timestamp, @exception, @user_id, @change_data)",
                sink.InsertSql);
        }

        [Fact]
        public void BuildRow_Event_FillsTheStandardColumnsWithTheUtcTime()
        {
            var sink = new MySqlLogSink(ConnectionString, TableName, _columns);

            var row = sink.BuildRow(BuildEvent());

            Assert.Equal("Saved \"currency\"", row.Get<string>("message"));
            Assert.Equal(nameof(LogEventLevel.Information), row.Get<string>("level"));
            Assert.Equal(new DateTime(2026, 11, 25, 8, 30, 0, DateTimeKind.Utc), row.Get<DateTime>("timestamp"));
            Assert.Null(row.Get<string?>("exception"));
        }

        [Fact]
        public void BuildRow_PropertiesPresent_StoresTheirTextCutToTheColumnLength()
        {
            var sink = new MySqlLogSink(ConnectionString, TableName, _columns);

            var row = sink.BuildRow(BuildEvent(new LogEventProperty(LogProperty.UserId, new ScalarValue("user-123456")), new LogEventProperty(LogProperty.ChangeData, new ScalarValue("{\"rate\":1}"))));

            Assert.Equal("user-", row.Get<string>(LogColumn.UserId));
            Assert.Equal("{\"rate\":1}", row.Get<string>(LogColumn.ChangeData));
        }

        [Fact]
        public void BuildRow_PropertyMissing_StoresNull()
        {
            var sink = new MySqlLogSink(ConnectionString, TableName, _columns);

            var row = sink.BuildRow(BuildEvent());

            Assert.Null(row.Get<string?>(LogColumn.UserId));
            Assert.Null(row.Get<string?>(LogColumn.ChangeData));
        }

        [Fact]
        public async Task EmitBatchAsync_UnreachableServer_ThrowsMySqlExceptionForSerilogToRetry()
        {
            var sink = new MySqlLogSink(ConnectionString, TableName, _columns);

            await Assert.ThrowsAsync<MySqlConnector.MySqlException>(() => sink.EmitBatchAsync([BuildEvent()]));
        }

        [Fact]
        public async Task OnEmptyBatchAsync_Sink_CompletesWithoutTouchingTheDatabase()
        {
            var sink = new MySqlLogSink(ConnectionString, TableName, _columns);

            await sink.OnEmptyBatchAsync();

            Assert.Equal(TableName, sink.TableName);
        }
    }
}
