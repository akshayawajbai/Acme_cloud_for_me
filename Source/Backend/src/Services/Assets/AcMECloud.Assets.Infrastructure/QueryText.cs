namespace AcMECloud.Assets.Infrastructure
{
    /// <summary>
    /// Raw SQL texts of the Assets microservice (MySQL 8, database AcmeCloud_SDB), for statements that are not a stored procedure.
    /// A repository runs them through IDapperHandler (AcMECloud.Persistence.Handlers); EF Core (AcMECloudSdbDbContext) is the other way to the same tables.
    /// Rules:
    /// - A text is a query of the existing system copied unchanged (or one the phase document in Doc/Migration asks for), against the existing
    ///   tables, views and columns of AcmeCloud_SDB under their existing names; never a database prefix (the connection selects the database).
    /// - Every value is a named parameter (@name), never concatenated into the text. If the existing query concatenated a value, the value becomes
    ///   a parameter with no other change to what the query does, and the case is reported to the owner.
    /// - Parameter names are the constants of Params.cs (without the @); stored procedure names are the constants of StoredProcedure.cs.
    /// - One constant per query, named {Feature}{Purpose} (for example AssetRegisterGetByStatus), with the feature's XML doc.
    /// - The result columns map by name to the PascalCase properties of the result class
    ///   (DapperHandler turns on MatchNamesWithUnderscores, so asset_register_name fills AssetRegisterName).
    /// - A missing table or column, or a slow query, is reported to the owner, never fixed here; each query used is recorded in
    ///   .claude/architecture/Assets/database.md.
    /// </summary>
    /// <example>
    /// <code>
    /// // illustrative: the real text is the existing system's query, with its existing table and column names
    /// public const string AssetRegisterGetByStatus = "SELECT asset_register_id, asset_register_name, status FROM assets_asset_register WHERE status = @p_status";
    /// // in the repository (Params.Assets.Status is "p_status"):
    /// var parameters = new DynamicParameters();
    /// parameters.Add(Params.Assets.Status, "Open", DbType.String);
    /// await dapperHandler.QueryAsync&lt;AssetRegisterResult&gt;(QueryText.AssetRegisterGetByStatus, parameters);
    /// </code>
    /// </example>
    public static class QueryText
    {
    }
}
