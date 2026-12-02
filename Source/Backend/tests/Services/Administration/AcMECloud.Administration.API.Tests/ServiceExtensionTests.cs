namespace AcMECloud.Administration.API.Tests
{
    /// <summary>
    /// Tests for <see cref="ServiceExtension"/>: the Administration API registers AcMECloudSsoDbContext (admin_portal, D-07.2) on the MySQL provider from
    /// ConnectionStrings:ConnString, never the other database's context, the Dapper handler, and the Ticket feature (phase Admin 07).
    /// </summary>
    public sealed class ServiceExtensionTests
    {
        private const string ConnString = "Server=127.0.0.1;Port=3306;Database=admin_portal;User=test;Password=test;";
        private const string AuditLogDB = "Server=127.0.0.1;Port=3306;Database=AcmeCloud_AuditLog;User=test;Password=test;";
        private const string MySqlProviderName = "MySql.EntityFrameworkCore";

        /// <summary>
        /// Builds the service collection with AddDIServicesSetup over an in-memory configuration holding the given connection strings.
        /// </summary>
        private static ServiceCollection BuildServices(string? connString, string? auditLogDb)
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
            return services;
        }

        [Fact]
        public void AddDIServicesSetup_Context_ResolvesAcMECloudSsoDbContextOnMySql()
        {
            using var provider = BuildServices(ConnString, AuditLogDB).BuildServiceProvider();
            using var scope = provider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<AcMECloudSsoDbContext>();

            Assert.Equal(MySqlProviderName, context.Database.ProviderName);
            Assert.Equal(ConnString, context.Database.GetConnectionString());
        }

        [Fact]
        public void AddDIServicesSetup_OtherDatabaseContext_IsNotRegistered()
        {
            using var provider = BuildServices(ConnString, AuditLogDB).BuildServiceProvider();
            using var scope = provider.CreateScope();

            Assert.Null(scope.ServiceProvider.GetService<AcMECloudSdbDbContext>());
        }

        [Fact]
        public void AddDIServicesSetup_DapperHandler_ResolvesDapperHandler()
        {
            using var provider = BuildServices(ConnString, AuditLogDB).BuildServiceProvider();
            using var scope = provider.CreateScope();

            Assert.IsType<DapperHandler>(scope.ServiceProvider.GetRequiredService<IDapperHandler>());
        }

        [Fact]
        public void AddDIServicesSetup_MissingConnString_ResolvingTheContextNamesTheSetting()
        {
            using var provider = BuildServices(null, AuditLogDB).BuildServiceProvider();
            using var scope = provider.CreateScope();

            var exception = Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<AcMECloudSsoDbContext>().Database.ProviderName);

            Assert.Contains(DBConnectionName.ConnString, exception.Message, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(typeof(ITicketRepository), typeof(TicketRepository))]
        [InlineData(typeof(IAccessRightRepository), typeof(AccessRightRepository))]
        [InlineData(typeof(IAccessRightService), typeof(AccessRightService))]
        [InlineData(typeof(ITicketService), typeof(TicketService))]
        public void AddDIServicesSetup_TicketFeature_IsRegisteredScoped(Type serviceType, Type implementationType)
        {
            var descriptor = Assert.Single(BuildServices(ConnString, AuditLogDB), service => service.ServiceType == serviceType);

            Assert.Equal(implementationType, descriptor.ImplementationType);
            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        }

        [Fact]
        public void AddDIServicesSetup_Clock_IsTheSystemClock()
        {
            using var provider = BuildServices(ConnString, AuditLogDB).BuildServiceProvider();

            Assert.Same(TimeProvider.System, provider.GetRequiredService<TimeProvider>());
        }
    }
}
