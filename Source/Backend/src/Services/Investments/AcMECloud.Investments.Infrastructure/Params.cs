namespace AcMECloud.Investments.Infrastructure
{
    /// <summary>
    /// Parameter names of the Investments microservice (MySQL 8, database AcmeCloud_SDB), used by the SQL texts (QueryText.cs) and the stored procedures
    /// (StoredProcedure.cs). Only parameter names live here: no SQL text, no procedure names.
    /// The names are grouped in nested static classes, the way the message catalog groups its texts:
    /// - Common: the parameters every procedure of every controller of this service can take (ActionId and the paging parameters), and any
    ///   parameter that two or more controllers of this service use. Use it as Params.Common.ActionId.
    /// - One class per API controller, named like the controller without the Controller suffix (Investments for InvestmentsController), that holds the
    ///   parameters only that controller's procedures take. Use it as Params.Investments.Id. Add a class when a controller is added.
    /// Rules:
    /// - The value is the parameter name exactly as the existing stored procedure declares it (for example p_action_id for IN p_action_id INT),
    ///   without the @ and whatever its naming convention. MySqlConnector binds a procedure parameter by that name; a SQL text in QueryText.cs
    ///   writes the same parameter as @name.
    /// - One constant per parameter, named after it in PascalCase without its prefix (for example ActionId for p_action_id, PageNumber for p_page_number).
    /// - A parameter is declared once: in Common when two or more controllers use it, otherwise in the class of its controller.
    /// - The names in Common are the skeleton's defaults: when an existing procedure declares its action or paging parameters under other names,
    ///   the constants it uses hold those existing names. An action value is always a DefaultNumber member (AcMECloud.Unified.Enums), never a
    ///   literal number.
    /// </summary>
    /// <example>
    /// <code>
    /// // in the repository:
    /// var parameters = new DynamicParameters();
    /// parameters.Add(Params.Common.ActionId, (int)DefaultNumber.Five, DbType.Int32);
    /// parameters.Add(Params.Investments.Id, id, DbType.Int32); // Params.Investments.Id is "p_id"
    /// </code>
    /// </example>
    public static class Params
    {
        /// <summary>
        /// Parameters shared by every controller of the Investments microservice: the action selector and the server-side list parameters
        /// (the fields of PagedQueryDTO).
        /// </summary>
        public static class Common
        {
            /// <summary>The action the stored procedure performs; pass a DefaultNumber member, for example (int)DefaultNumber.One for an insert.</summary>
            public const string ActionId = "p_action_id";

            /// <summary>The page to return, starting at 1 (PagedQueryDTO.PageNumber).</summary>
            public const string PageNumber = "p_page_number";

            /// <summary>The number of rows in a page (PagedQueryDTO.PageSize).</summary>
            public const string PageSize = "p_page_size";

            /// <summary>The search text, or NULL for no search (PagedQueryDTO.Search).</summary>
            public const string Search = "p_search";

            /// <summary>The sort column name, matched against a CASE whitelist in the procedure, never concatenated into SQL (PagedQueryDTO.SortBy).</summary>
            public const string SortBy = "p_sort_by";

            /// <summary>1 for a descending sort, 0 for ascending (PagedQueryDTO.SortDescending; TINYINT(1) in the procedure).</summary>
            public const string SortDescending = "p_sort_descending";
        }

        /// <summary>
        /// Parameters of the InvestmentsController procedures that no other controller uses; constants are added per feature.
        /// </summary>
        public static class Investments
        {
        }
    }
}
