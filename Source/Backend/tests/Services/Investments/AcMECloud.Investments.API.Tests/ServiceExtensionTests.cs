namespace AcMECloud.Investments.API.Tests
{
    /// <summary>
    /// Tests for <see cref="ServiceExtension"/>: the Investments API registers AcMECloudSdbDbContext (AcmeCloud_SDB) on the MySQL provider from ConnectionStrings:ConnString,
    /// never the other database's context, and the Dapper handler on ConnString.
    /// </summary>
    public sealed class ServiceExtensionTests
    {
        private const string ConnString = "Server=127.0.0.1;Port=3306;Database=AcmeCloud_SDB;User=test;Password=test;";
        private const string AuditLogDB = "Server=127.0.0.1;Port=3306;Database=AcmeCloud_AuditLog;User=test;Password=test;";
        private const string MySqlProviderName = "MySql.EntityFrameworkCore";

        /// <summary>
        /// Builds a provider with AddDIServicesSetup over an in-memory configuration holding the given connection strings.
        /// </summary>
        private static ServiceProvider BuildProvider(string? connString, string? auditLogDb)
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    [$"ConnectionStrings:{DBConnectionName.ConnString}"] = connString,
                    [$"ConnectionStrings:{DBConnectionName.AuditLogDB}"] = auditLogDb,
                })
                .Build();
            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddDIServicesSetup(configuration);
            return services.BuildServiceProvider();
        }

        [Fact]
        public void AddDIServicesSetup_Context_ResolvesAcMECloudSdbDbContextOnMySql()
        {
            using var provider = BuildProvider(ConnString, AuditLogDB);
            using var scope = provider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<AcMECloudSdbDbContext>();

            Assert.Equal(MySqlProviderName, context.Database.ProviderName);
            Assert.Equal(ConnString, context.Database.GetConnectionString());
        }

        [Fact]
        public void AddDIServicesSetup_OtherDatabaseContext_IsNotRegistered()
        {
            using var provider = BuildProvider(ConnString, AuditLogDB);
            using var scope = provider.CreateScope();

            Assert.Null(scope.ServiceProvider.GetService<AcMECloudSsoDbContext>());
        }

        [Fact]
        public void AddDIServicesSetup_DapperHandler_ResolvesDapperHandler()
        {
            using var provider = BuildProvider(ConnString, AuditLogDB);
            using var scope = provider.CreateScope();

            Assert.IsType<DapperHandler>(scope.ServiceProvider.GetRequiredService<IDapperHandler>());
        }

        [Fact]
        public void AddDIServicesSetup_MissingConnString_ResolvingTheContextNamesTheSetting()
        {
            using var provider = BuildProvider(null, AuditLogDB);
            using var scope = provider.CreateScope();

            var exception = Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<AcMECloudSdbDbContext>().Database.ProviderName);

            Assert.Contains(DBConnectionName.ConnString, exception.Message, StringComparison.Ordinal);
        }
    }
}
