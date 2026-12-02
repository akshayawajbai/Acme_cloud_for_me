namespace AcMECloud.Core.Tests.Extension
{
    /// <summary>
    /// Tests for <see cref="SerilogExtension"/>: argument checks, the file sink, and the fall back to console and file when the audit database cannot be reached.
    /// </summary>
    [Collection(SerilogGlobalState.Name)]
    public sealed class SerilogExtensionTests: IDisposable
    {
        private const string LogName = "CoreTests";
        private const string AuditLogConnection = "Server=127.0.0.1;Port=3306;Database=AcmeCloud_AuditLog;User=test;Password=test;";

        private readonly string _contentRoot = Path.Combine(Path.GetTempPath(), "acme-core-tests", Guid.NewGuid().ToString("N"));
        private readonly Serilog.ILogger _previousLogger = Log.Logger;
        private readonly TextWriter _previousConsole = Console.Out;

        /// <summary>
        /// Closes the logger the test created, gives the console back and removes the temporary log folder.
        /// </summary>
        public void Dispose()
        {
            Log.CloseAndFlush();
            Log.Logger = _previousLogger;
            Console.SetOut(_previousConsole);
            if (Directory.Exists(_contentRoot))
            {
                Directory.Delete(_contentRoot, recursive: true);
            }
        }

        /// <summary>
        /// Reads every line the rolling file of the test host holds, after the logger has been flushed.
        /// </summary>
        private string ReadLogFile()
        {
            Log.CloseAndFlush();
            string[] files = Directory.GetFiles(Path.Combine(_contentRoot, "serilogs"), $"{LogName}_*.log");
            Assert.Single(files);
            return File.ReadAllText(files[0]);
        }

        [Fact]
        public void AddSerilogConfiguration_NullHostBuilder_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => SerilogExtension.AddSerilogConfiguration(null!, _contentRoot, null, LogName));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void AddSerilogConfiguration_BlankContentRoot_ThrowsArgumentException(string? contentRoot)
        {
            var builder = new HostBuilder();

            Assert.ThrowsAny<ArgumentException>(() => builder.AddSerilogConfiguration(contentRoot!, null, LogName));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void AddSerilogConfiguration_BlankLogName_ThrowsArgumentException(string? logName)
        {
            var builder = new HostBuilder();

            Assert.ThrowsAny<ArgumentException>(() => builder.AddSerilogConfiguration(_contentRoot, null, logName!));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void AddSerilogConfiguration_NoConnectionString_WritesToTheRollingFileWithoutWarning(string? connectionString)
        {
            var console = new StringWriter();
            Console.SetOut(console);
            var builder = new HostBuilder();

            builder.AddSerilogConfiguration(_contentRoot, connectionString, LogName);
            Log.Information("hello from the core tests");
            string fileText = ReadLogFile();

            Assert.Contains("hello from the core tests", fileText, StringComparison.Ordinal);
            Assert.DoesNotContain("audit database not reachable", console.ToString(), StringComparison.Ordinal);
        }

        [Fact]
        public void AddSerilogConfiguration_UnreachableAuditDatabase_WarnsAndKeepsLoggingToTheFile()
        {
            var console = new StringWriter();
            Console.SetOut(console);
            var builder = new HostBuilder();

            builder.AddSerilogConfiguration(_contentRoot, "Host=127.0.0.1;Port=1;Database=AcmeCloud_AuditLog;Username=nobody;Password=none", LogName);
            Log.Information("still logged to the file");
            string fileText = ReadLogFile();

            string consoleText = console.ToString();
            Assert.Contains("audit database not reachable", consoleText, StringComparison.Ordinal);
            Assert.Contains(LogName, consoleText, StringComparison.Ordinal);
            Assert.Contains("still logged to the file", fileText, StringComparison.Ordinal);
        }

        [Fact]
        public void AddSerilogConfiguration_MalformedConnectionString_WarnsInsteadOfThrowing()
        {
            var console = new StringWriter();
            Console.SetOut(console);
            var builder = new HostBuilder();

            builder.AddSerilogConfiguration(_contentRoot, "this is not a connection string", LogName);

            Assert.Contains("audit database not reachable", console.ToString(), StringComparison.Ordinal);
            Assert.Contains(nameof(ArgumentException), console.ToString(), StringComparison.Ordinal);
        }

        [Fact]
        public void AddSerilogConfiguration_Configuration_ReplacesTheStaticLogger()
        {
            var builder = new HostBuilder();
            var before = Log.Logger;

            builder.AddSerilogConfiguration(_contentRoot, null, LogName);

            Assert.NotSame(before, Log.Logger);
        }

        [Fact]
        public void CreateMySqlSinks_LogName_GivesTheFourLowerCaseTables()
        {
            var sinks = SerilogExtension.CreateMySqlSinks(AuditLogConnection, Constant.LogName.Administration);

            Assert.Equal(
                ["administration_audit_log", "administration_error_logs", "administration_warning_logs", "administration_debug_logs"],
                sinks.Select(entry => entry.Sink.TableName));
        }

        [Fact]
        public void CreateMySqlSinks_AuditTable_TakesEventsWithChangeDataAndKeepsTheFourAuditColumns()
        {
            var (sink, filter) = SerilogExtension.CreateMySqlSinks(AuditLogConnection, Constant.LogName.Masters)[0];
            var template = new MessageTemplateParser().Parse("audit");
            var withChange = new LogEvent(DateTimeOffset.UtcNow, LogEventLevel.Information, null, template, [new LogEventProperty(LogProperty.ChangeData, new ScalarValue("{}"))]);
            var withoutChange = new LogEvent(DateTimeOffset.UtcNow, LogEventLevel.Information, null, template, []);

            Assert.True(filter(withChange));
            Assert.False(filter(withoutChange));
            Assert.Contains("`user_id` VARCHAR(256)", sink.CreateTableSql, StringComparison.Ordinal);
            Assert.Contains("`controller_name` VARCHAR(256)", sink.CreateTableSql, StringComparison.Ordinal);
            Assert.Contains("`action_name` VARCHAR(256)", sink.CreateTableSql, StringComparison.Ordinal);
            Assert.Contains("`change_data` LONGTEXT", sink.CreateTableSql, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(1, LogEventLevel.Error)]
        [InlineData(2, LogEventLevel.Warning)]
        [InlineData(3, LogEventLevel.Debug)]
        public void CreateMySqlSinks_LevelTables_TakeOnlyTheirLevel(int index, LogEventLevel level)
        {
            var (sink, filter) = SerilogExtension.CreateMySqlSinks(AuditLogConnection, Constant.LogName.Masters)[index];
            var template = new MessageTemplateParser().Parse("level");

            Assert.True(filter(new LogEvent(DateTimeOffset.UtcNow, level, null, template, [])));
            Assert.False(filter(new LogEvent(DateTimeOffset.UtcNow, LogEventLevel.Information, null, template, [])));
            Assert.DoesNotContain("change_data", sink.CreateTableSql, StringComparison.Ordinal);
        }

        [Fact]
        public void AddSerilogConfiguration_Configuration_WritesInformationButFiltersFrameworkNoise()
        {
            var builder = new HostBuilder();
            builder.AddSerilogConfiguration(_contentRoot, null, LogName);

            Log.ForContext("SourceContext", "Microsoft.AspNetCore.Hosting").Information("framework noise below warning");
            Log.ForContext("SourceContext", "Microsoft.AspNetCore.Hosting").Warning("framework warning kept");
            Log.ForContext("SourceContext", "Microsoft.Hosting.Lifetime").Information("lifetime information kept");
            Log.ForContext("SourceContext", "AcMECloud.Grant").Debug("debug is below the minimum level");
            string fileText = ReadLogFile();

            Assert.DoesNotContain("framework noise below warning", fileText, StringComparison.Ordinal);
            Assert.Contains("framework warning kept", fileText, StringComparison.Ordinal);
            Assert.Contains("lifetime information kept", fileText, StringComparison.Ordinal);
            Assert.DoesNotContain("debug is below the minimum level", fileText, StringComparison.Ordinal);
        }
    }
}
