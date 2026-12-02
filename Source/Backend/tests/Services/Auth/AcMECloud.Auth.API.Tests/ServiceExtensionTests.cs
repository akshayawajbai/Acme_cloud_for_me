namespace AcMECloud.Auth.API.Tests
{
    /// <summary>
    /// Tests for <see cref="ServiceExtension"/>: the Auth API registers AcMECloudSsoDbContext (admin_portal) on the MySQL provider from ConnectionStrings:ConnString,
    /// never the other database's context, and the Dapper handler on ConnString; the sign-in of phase Admin 01 (the portal user source, the
    /// existing system's password encryption, the SSO and forgot-password code stores, the JWT issuer); and the Pilot, Staging and Live settings
    /// hold no LegacyPassword secret.
    /// </summary>
    public sealed class ServiceExtensionTests
    {
        private const string ConnString = "Server=127.0.0.1;Port=3306;Database=admin_portal;User=test;Password=test;";
        private const string AuditLogDB = "Server=127.0.0.1;Port=3306;Database=AcmeCloud_AuditLog;User=test;Password=test;";
        private const string MySqlProviderName = "MySql.EntityFrameworkCore";
        private const string TestKey = "0123456789-0123456789-0123456789-ABCDEFG";

        /// <summary>
        /// Builds the configuration: the connection strings and a JWT key.
        /// </summary>
        private static IConfiguration BuildConfiguration(string? connString, string? auditLogDb)
        {
            var values = new Dictionary<string, string?>
            {
                [$"ConnectionStrings:{DBConnectionName.ConnString}"] = connString,
                [$"ConnectionStrings:{DBConnectionName.AuditLogDB}"] = auditLogDb,
                ["JWTSetting:SecurityKey"] = TestKey,
            };
            return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        }

        /// <summary>
        /// Builds a provider with AddDIServicesSetup over the configuration.
        /// </summary>
        private static ServiceProvider BuildProvider(string? connString, string? auditLogDb)
        {
            var configuration = BuildConfiguration(connString, auditLogDb);
            var services = new ServiceCollection();
            services.AddSingleton(configuration);
            services.AddLogging();
            services.AddScoped(_ => new UserContextData());
            services.AddAuthenticationSetup(configuration);
            services.AddDIServicesSetup(configuration);
            return services.BuildServiceProvider();
        }

        /// <summary>
        /// Finds the folder of the Auth API project from the test output folder.
        /// </summary>
        private static string ApiProjectFolder()
        {
            var folder = new DirectoryInfo(AppContext.BaseDirectory);
            while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "AcMECloud.slnx")))
            {
                folder = folder.Parent;
            }

            Assert.NotNull(folder);
            return Path.Combine(folder.FullName, "src", "Services", "Auth", "AcMECloud.Auth.API");
        }

        [Fact]
        public void AddDIServicesSetup_Context_ResolvesAcMECloudSsoDbContextOnMySql()
        {
            using var provider = BuildProvider(ConnString, AuditLogDB);
            using var scope = provider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<AcMECloudSsoDbContext>();

            Assert.Equal(MySqlProviderName, context.Database.ProviderName);
            Assert.Equal(ConnString, context.Database.GetConnectionString());
        }

        [Fact]
        public void AddDIServicesSetup_OtherDatabaseContext_IsNotRegistered()
        {
            using var provider = BuildProvider(ConnString, AuditLogDB);
            using var scope = provider.CreateScope();

            Assert.Null(scope.ServiceProvider.GetService<AcMECloudSdbDbContext>());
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

            var exception = Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<AcMECloudSsoDbContext>().Database.ProviderName);

            Assert.Contains(DBConnectionName.ConnString, exception.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void AddDIServicesSetup_SignIn_ResolvesThePortalSourceTheCipherTheStoresAndTheJwtGenerator()
        {
            using var provider = BuildProvider(ConnString, AuditLogDB);
            using var scope = provider.CreateScope();

            Assert.NotNull(scope.ServiceProvider.GetRequiredService<IAuthenticationService>());
            Assert.IsType<PortalSignInUserSource>(scope.ServiceProvider.GetRequiredService<ISignInUserSource>());
            Assert.IsType<LegacyPasswordCipher>(scope.ServiceProvider.GetRequiredService<ILegacyPasswordCipher>());
            Assert.IsType<JwtTokenGenerator>(scope.ServiceProvider.GetRequiredService<IAccessTokenGenerator>());
            Assert.IsType<MemorySsoCodeStore>(scope.ServiceProvider.GetRequiredService<ISsoCodeStore>());
            Assert.IsType<MemoryResetCodeStore>(scope.ServiceProvider.GetRequiredService<IResetCodeStore>());
        }

        [Fact]
        public void AddDIServicesSetup_UserManagement_ResolvesTheRepositoriesAndServicesOfPhaseAdmin02()
        {
            using var provider = BuildProvider(ConnString, AuditLogDB);
            using var scope = provider.CreateScope();

            Assert.IsType<AccessRightRepository>(scope.ServiceProvider.GetRequiredService<IAccessRightRepository>());
            Assert.IsType<UserRepository>(scope.ServiceProvider.GetRequiredService<IUserRepository>());
            Assert.IsType<RoleRepository>(scope.ServiceProvider.GetRequiredService<IRoleRepository>());
            Assert.IsType<UserRightsRepository>(scope.ServiceProvider.GetRequiredService<IUserRightsRepository>());
            Assert.NotNull(scope.ServiceProvider.GetRequiredService<IAccessRightService>());
            Assert.NotNull(scope.ServiceProvider.GetRequiredService<IUserService>());
            Assert.NotNull(scope.ServiceProvider.GetRequiredService<IRoleService>());
            Assert.NotNull(scope.ServiceProvider.GetRequiredService<IUserRightsService>());
            Assert.NotNull(scope.ServiceProvider.GetRequiredService<IProfileService>());
        }

        /// <summary>
        /// Pilot, Staging and Live hold only placeholders for the LegacyPassword values; Development holds the local development values (owner decision 2026-11-26, ADR-013).
        /// </summary>
        /// <param name="environment">The environment whose settings file is read.</param>
        [Theory]
        [InlineData("Pilot")]
        [InlineData("Staging")]
        [InlineData("Live")]
        public void CommittedSettings_HoldOnlyLegacyPasswordPlaceholders(string environment)
        {
            var configuration = new ConfigurationBuilder().AddJsonFile(Path.Combine(ApiProjectFolder(), $"appsettings.{environment}.json")).Build();

            Assert.StartsWith("<set-", configuration["LegacyPassword:Salt"], StringComparison.Ordinal);
            Assert.StartsWith("<set-", configuration["LegacyPassword:InitVector"], StringComparison.Ordinal);
            Assert.Empty(configuration.GetSection("DemoSignIn").GetChildren());
        }
    }
}
