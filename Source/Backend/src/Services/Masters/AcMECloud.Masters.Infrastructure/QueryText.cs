namespace AcMECloud.Masters.Infrastructure
{
    /// <summary>
    /// Raw SQL texts of the Masters microservice (MySQL 8, database admin_portal), for statements that are not a stored procedure.
    /// A repository runs them through IDapperHandler (AcMECloud.Persistence.Handlers); EF Core (AcMECloudSsoDbContext) is the other way to the same tables.
    /// Rules:
    /// - A text is a query of the existing system copied unchanged (or one the phase document in Doc/Migration asks for), against the existing
    ///   tables, views and columns of admin_portal under their existing names; never a database prefix (the connection selects the database).
    /// - Every value is a named parameter (@name), never concatenated into the text. If the existing query concatenated a value, the value becomes
    ///   a parameter with no other change to what the query does, and the case is reported to the owner.
    /// - Parameter names are the constants of Params.cs (without the @); stored procedure names are the constants of StoredProcedure.cs.
    /// - One constant per query, named {Feature}{Purpose} (for example CurrencyGetByStatus), with the feature's XML doc.
    /// - The result columns map by name to the PascalCase properties of the result class
    ///   (DapperHandler turns on MatchNamesWithUnderscores, so currency_name fills CurrencyName).
    /// - A missing table or column, or a slow query, is reported to the owner, never fixed here; each query used is recorded in
    ///   .claude/architecture/Masters/database.md.
    /// </summary>
    /// <example>
    /// <code>
    /// // illustrative: the real text is the existing system's query, with its existing table and column names
    /// public const string CurrencyGetByStatus = "SELECT currency_id, currency_name, status FROM masters_currency WHERE status = @p_status";
    /// // in the repository (Params.Masters.Status is "p_status"):
    /// var parameters = new DynamicParameters();
    /// parameters.Add(Params.Masters.Status, "Open", DbType.String);
    /// await dapperHandler.QueryAsync&lt;CurrencyResult&gt;(QueryText.CurrencyGetByStatus, parameters);
    /// </code>
    /// </example>
    public static class QueryText
    {
    }
}
