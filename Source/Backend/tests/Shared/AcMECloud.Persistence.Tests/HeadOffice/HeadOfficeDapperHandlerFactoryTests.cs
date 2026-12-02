namespace AcMECloud.Persistence.Tests.HeadOffice
{
    /// <summary>
    /// Tests for <see cref="HeadOfficeDapperHandlerFactory"/> and <see cref="HeadOfficeDapperHandler"/> (ADR-020): a handler is made only with
    /// configured settings and a plain database name, and it connects only to that head-office database, never to ConnectionStrings:ConnString.
    /// </summary>
    public sealed class HeadOfficeDapperHandlerFactoryTests
    {
        private const string PortalConnection = "Server=portal-host;Database=admin_portal;User ID=portal;Password=portal-secret";

        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:ConnString"] = PortalConnection }).Build();

        /// <summary>
        /// Builds the factory over the given settings.
        /// </summary>
        private static HeadOfficeDapperHandlerFactory CreateFactory(HeadOfficeDatabaseSetting settings)
        {
            return new HeadOfficeDapperHandlerFactory(_configuration, Options.Create(settings));
        }

        /// <summary>
        /// Settings with a server, account and password.
        /// </summary>
        private static HeadOfficeDatabaseSetting Configured()
        {
            return new HeadOfficeDatabaseSetting { Server = "localhost", Port = 3307, User = "acme_ho_auth", Password = "test-only", SslMode = "Required" };
        }

        [Fact]
        public void Create_ConfiguredAndPlainName_MakesAHeadOfficeHandler()
        {
            var handler = CreateFactory(Configured()).Create("sdbinm");

            Assert.IsType<HeadOfficeDapperHandler>(handler);
        }

        [Theory]
        [InlineData("")]
        [InlineData("sdbinm;Database=admin_portal")]
        [InlineData("sdb inm")]
        [InlineData("../admin_portal")]
        [InlineData("x123456789x123456789x123456789x123456789x123456789x123456789x12345")]
        public void Create_DatabaseNameThatIsNotAPlainName_ReturnsNull(string databaseName)
        {
            Assert.Null(CreateFactory(Configured()).Create(databaseName));
        }

        [Theory]
        [InlineData("admin_portal")]
        [InlineData("ADMIN_PORTAL")]
        [InlineData("AcmeCloud_SDB")]
        [InlineData("AcmeCloud_AuditLog")]
        [InlineData("mysql")]
        [InlineData("information_schema")]
        public void Create_ReservedDatabaseName_ReturnsNull(string databaseName)
        {
            Assert.Null(CreateFactory(Configured()).Create(databaseName));
        }

        [Theory]
        [InlineData("None")]
        [InlineData("none")]
        public void Create_UnencryptedConnection_ReturnsNull(string sslMode)
        {
            var settings = Configured();
            settings.SslMode = sslMode;

            Assert.Null(CreateFactory(settings).Create("sdbinm"));
        }

        [Theory]
        [InlineData("", "acme_ho_auth", "secret")]
        [InlineData("localhost", "", "secret")]
        [InlineData("localhost", "acme_ho_auth", "")]
        [InlineData("<set-locally>", "<set-locally>", "<set-locally>")]
        [InlineData("localhost", "acme_ho_auth", "<set-from-environment>")]
        public void Create_SettingsNotConfigured_ReturnsNull(string server, string user, string password)
        {
            Assert.Null(CreateFactory(new HeadOfficeDatabaseSetting { Server = server, User = user, Password = password }).Create("sdbinm"));
        }

        [Fact]
        public void GetConnectionString_IsTheHeadOfficeDatabaseNeverTheServicesOwn()
        {
            var handler = new ExposedHeadOfficeDapperHandler(_configuration, "Server=localhost;Database=sdbinm");

            Assert.Equal("Server=localhost;Database=sdbinm", handler.ConnectionStringUsed);
        }

        /// <summary>
        /// Exposes the connection string a head-office handler opens, for the test above.
        /// </summary>
        private sealed class ExposedHeadOfficeDapperHandler(IConfiguration configuration, string connectionString): HeadOfficeDapperHandler(configuration, connectionString)
        {
            /// <summary>Gets the connection string every call of the handler would open.</summary>
            public string ConnectionStringUsed => GetConnectionString();
        }
    }
}
