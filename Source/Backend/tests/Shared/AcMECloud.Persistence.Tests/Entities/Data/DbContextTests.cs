namespace AcMECloud.Persistence.Tests.Entities.Data
{
    /// <summary>
    /// Tests for the two database-first contexts, <see cref="AcMECloudSdbDbContext"/> and <see cref="AcMECloudSsoDbContext"/>: they take their
    /// options from the host (no OnConfiguring, so the connection always comes from appsettings), build their model through the hand-written
    /// OnModelCreatingPartial, and run on the MySQL provider.
    /// </summary>
    public sealed class DbContextTests
    {
        private const string MySqlConnection = "Server=127.0.0.1;Port=3306;Database=AcmeCloud_SDB;User=test;Password=test;";
        private const string MySqlProviderName = "MySql.EntityFrameworkCore";

        [Theory]
        [InlineData(typeof(AcMECloudSdbDbContext))]
        [InlineData(typeof(AcMECloudSsoDbContext))]
        public void Context_Type_DoesNotOverrideOnConfiguring(Type contextType)
        {
            ArgumentNullException.ThrowIfNull(contextType);

            var method = contextType.GetMethod("OnConfiguring", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);

            Assert.Null(method);
        }

        [Fact]
        public void SdbContext_InMemory_BuildsTheModel()
        {
            var options = new DbContextOptionsBuilder<AcMECloudSdbDbContext>().UseInMemoryDatabase(nameof(SdbContext_InMemory_BuildsTheModel)).Options;
            using var context = new AcMECloudSdbDbContext(options);

            Assert.NotNull(context.Model);
        }

        [Fact]
        public void SsoContext_InMemory_BuildsTheModel()
        {
            var options = new DbContextOptionsBuilder<AcMECloudSsoDbContext>().UseInMemoryDatabase(nameof(SsoContext_InMemory_BuildsTheModel)).Options;
            using var context = new AcMECloudSsoDbContext(options);

            Assert.NotNull(context.Model);
        }

        [Fact]
        public void SdbContext_UseMySQL_RunsOnTheMySqlProvider()
        {
            var options = new DbContextOptionsBuilder<AcMECloudSdbDbContext>().UseMySQL(MySqlConnection).Options;
            using var context = new AcMECloudSdbDbContext(options);

            Assert.Equal(MySqlProviderName, context.Database.ProviderName);
        }

        [Fact]
        public void SsoContext_UseMySQL_RunsOnTheMySqlProvider()
        {
            var options = new DbContextOptionsBuilder<AcMECloudSsoDbContext>().UseMySQL(MySqlConnection).Options;
            using var context = new AcMECloudSsoDbContext(options);

            Assert.Equal(MySqlProviderName, context.Database.ProviderName);
        }
    }
}
