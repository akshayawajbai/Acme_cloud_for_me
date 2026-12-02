namespace AcMECloud.Administration.Infrastructure
{
    /// <summary>
    /// Stored procedure names of the Administration microservice (MySQL 8, database admin_portal). A repository runs them through IDapperHandler with
    /// CommandType.StoredProcedure and the parameters named in Params.cs. Only procedure names live here.
    /// Rules:
    /// - The procedures already exist in admin_portal (the existing system's database) and are used exactly as they are: the value is the existing
    ///   procedure's name copied exactly, whatever its naming convention, with no database prefix (the connection selects the database).
    ///   A procedure is never created, altered or renamed from this repository.
    /// - Pass exactly the parameters the existing procedure declares, under the names in Params.cs, and map the columns it returns to a Result DTO.
    ///   MySqlConnector binds the parameters of a procedure by name, so their order in DynamicParameters does not matter; a MySQL parameter
    ///   has no default value, so pass every one the procedure declares (null for an empty value).
    /// - If the procedure selects its branch by an action parameter, pass the value it expects as a DefaultNumber member, never a literal.
    /// - One constant per procedure, named after what it does in PascalCase (for example TicketManage), with an XML doc that says what the existing
    ///   procedure does and lists the action values it handles.
    /// - A missing, wrong or slow procedure is reported to the owner, never fixed here; each procedure used is recorded in
    ///   .claude/architecture/Administration/database.md.
    /// </summary>
    /// <example>
    /// <code>
    /// /// &lt;summary&gt;Existing procedure for Ticket operations, selected by its action parameter (values as the existing procedure defines them).&lt;/summary&gt;
    /// public const string TicketManage = "usp_administration_ticket_manage"; // illustrative: the existing procedure's own name, copied exactly
    /// // in the repository: await dapperHandler.QueryAsync&lt;TicketResult&gt;(StoredProcedure.TicketManage, parameters, CommandType.StoredProcedure);
    /// </code>
    /// </example>
    public static class StoredProcedure
    {
    }
}
