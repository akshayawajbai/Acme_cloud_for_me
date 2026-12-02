namespace AcMECloud.Persistence.Tests.Handlers
{
    /// <summary>
    /// Tests for <see cref="DapperHandler"/>: it opens a MySQL (MySqlConnector) connection on ConnectionStrings:ConnString and names the missing
    /// setting when it is not configured.
    /// </summary>
    public sealed class DapperHandlerTests
    {
        // Nothing listens on port 1, so opening the connection fails at once with a MySqlConnector error.
        private const string UnreachableMySql = "Server=127.0.0.1;Port=1;Database=AcmeCloud_SDB;User=test;Password=test;Connection Timeout=2;";
        private const string SelectOne = "SELECT 1";

        /// <summary>
        /// Builds a configuration holding only the given ConnString connection string.
        /// </summary>
        private static IConfiguration BuildConfiguration(string? connString)
        {
            return new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    [$"ConnectionStrings:{DBConnectionName.ConnString}"] = connString,
                })
                .Build();
        }

        [Fact]
        public async Task DapperHandler_MissingConnString_ThrowsAndNamesConnString()
        {
            var handler = new DapperHandler(BuildConfiguration(null));

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.ExecuteScalarAsync<int>(SelectOne));

            Assert.Contains(DBConnectionName.ConnString, exception.Message, StringComparison.Ordinal);
        }

        [Fact]
        public async Task DapperHandler_UnreachableServer_FailsWithMySqlException()
        {
            var handler = new DapperHandler(BuildConfiguration(UnreachableMySql));

            await Assert.ThrowsAsync<MySqlException>(() => handler.QueryAsync<int>(SelectOne));
        }
    }
}
