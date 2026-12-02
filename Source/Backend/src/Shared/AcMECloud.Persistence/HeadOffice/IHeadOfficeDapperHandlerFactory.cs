namespace AcMECloud.Persistence.HeadOffice
{
    /// <summary>
    /// Makes the Dapper handler of one head-office database from its database name (ADR-020). The name comes from
    /// admin_portal.head_office.DB_NAME of a registered, activated head office; the server and account come from the HeadOfficeDatabase
    /// settings. Never from a value the browser sent, never from head_office.HOST_NAME / USERNAME / PASSWORD.
    /// </summary>
    public interface IHeadOfficeDapperHandlerFactory
    {
        /// <summary>
        /// Makes the Dapper handler of a head-office database, or answers null when it cannot be made.
        /// </summary>
        /// <remarks>
        /// Null when the HeadOfficeDatabase settings are not configured or the database name is not a plain MySQL name (letters, digits,
        /// underscore, 1 to 64 characters). The caller answers "not available"; there is no fallback to another database.
        /// </remarks>
        /// <param name="databaseName">The head office's DB_NAME.</param>
        /// <returns>The handler of that database, or null.</returns>
        IDapperHandler? Create(string databaseName);
    }
}
