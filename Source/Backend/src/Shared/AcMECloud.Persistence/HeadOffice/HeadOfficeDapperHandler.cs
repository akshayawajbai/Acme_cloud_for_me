namespace AcMECloud.Persistence.HeadOffice
{
    /// <summary>
    /// The Dapper handler of one head-office database (ADR-020): the same calls as <see cref="DapperHandler"/>, each opening its own connection,
    /// on the connection string built by <see cref="HeadOfficeDapperHandlerFactory"/> for that database. Made per request, never shared between
    /// requests or head offices, and never falling back to ConnectionStrings:ConnString.
    /// </summary>
    /// <param name="configuration">Application configuration (required by the base handler; its ConnString is not used here).</param>
    /// <param name="connectionString">The connection string of the head-office database.</param>
    public class HeadOfficeDapperHandler(IConfiguration configuration, string connectionString): DapperHandler(configuration)
    {
        /// <summary>
        /// Gets the connection string of the head-office database this handler was made for.
        /// </summary>
        /// <remarks>
        /// Replaces ConnectionStrings:ConnString of the base handler, so no call of this handler can reach the service's own database.
        /// </remarks>
        /// <returns>The head-office connection string.</returns>
        protected override string GetConnectionString()
        {
            return connectionString;
        }
    }
}
