namespace AcMECloud.Administration.Infrastructure
{
    /// <summary>
    /// Raw SQL texts of the Administration microservice (MySQL 8, database admin_portal, D-07.2), for statements that are not a stored procedure.
    /// A repository runs them through IDapperHandler (AcMECloud.Persistence.Handlers).
    /// Rules:
    /// - A text is a query of the existing system copied unchanged (the legacy MySQL "?NAME" parameters written "@NAME"), or one the phase document
    ///   asks for, against the existing tables and columns under their existing names; never a database prefix (the connection selects the database).
    /// - Every value is a named parameter (@name), never concatenated into the text.
    /// - Parameter names are the constants of Params.cs (without the @).
    /// - The result columns map by name to the PascalCase properties of the result class (DapperHandler turns on MatchNamesWithUnderscores).
    /// - A missing table or column, or a slow query, is reported to the owner, never fixed here; each query used is recorded in
    ///   .claude/architecture/Administration/database.md.
    /// </summary>
    public static class QueryText
    {
        #region Ticket (legacy Bosco.SQL/TroubleTicket/TroubleTicketSQL.cs, phase Admin 07)

        /// <summary>
        /// The shared select list of a ticket, derived from the legacy TroubleTicket.FetchAll: the same columns, the status and priority names and
        /// the legacy DATE_FORMAT, plus the numeric STATUS and PRIORITY the page needs for its buttons (the legacy read them from the names).
        /// The status name of 3 is "In Progress", the text the legacy page showed (LocalizeStatusValue) for the query's "Inprogress".
        /// </summary>
        private const string TicketColumns = "SELECT TICKET_ID,HEAD_OFFICE_CODE,BRANCH_OFFICE_CODE,SUBJECT,STATUS," +
            "CASE WHEN STATUS=1 THEN 'Posted' " +
            "WHEN STATUS=2 THEN 'Completed' " +
            "WHEN STATUS=3 THEN 'In Progress' " +
            "WHEN STATUS=4 THEN 'Clarification' " +
            "END AS STATUS_NAME," +
            "DESCRIPTION,PRIORITY,CASE WHEN PRIORITY=1 THEN 'High' " +
            "WHEN PRIORITY=2 THEN 'Medium' ELSE 'Low' END AS PRIORITY_NAME, " +
            "DATE_FORMAT(POSTED_DATE,'%b %d %Y %h:%i %p') AS POSTED_ON, " +
            "DATE_FORMAT(COMPLETED_DATE,'%b %d %Y %h:%i %p') AS COMPLETED_ON, " +
            "POSTED_BY,REPLIED_TICKET_ID,USER_NAME FROM TROUBLE_TICKET ";

        /// <summary>
        /// The filter of the ticket list, derived from the legacy TroubleTicket.FetchAll (REPLIED_TICKET_ID=0 and the optional head office and branch
        /// office), with the status filter and the search the owner allowed with server paging (D-07.5). A NULL parameter does not filter.
        /// </summary>
        private const string TicketListFilter = "WHERE REPLIED_TICKET_ID=0 " +
            "AND (@HEAD_OFFICE_CODE IS NULL OR HEAD_OFFICE_CODE=@HEAD_OFFICE_CODE) " +
            "AND (@BRANCH_OFFICE_CODE IS NULL OR BRANCH_OFFICE_CODE=@BRANCH_OFFICE_CODE) " +
            "AND (@STATUS IS NULL OR STATUS=@STATUS) " +
            "AND (@SEARCH IS NULL OR SUBJECT LIKE CONCAT('%',@SEARCH,'%') OR DESCRIPTION LIKE CONCAT('%',@SEARCH,'%') " +
            "OR USER_NAME LIKE CONCAT('%',@SEARCH,'%') OR BRANCH_OFFICE_CODE LIKE CONCAT('%',@SEARCH,'%') OR CAST(TICKET_ID AS CHAR)=@SEARCH) ";

        /// <summary>
        /// The existing ticket list (legacy TroubleTicket.FetchAll), kept for reference: the tickets (REPLIED_TICKET_ID=0), newest first, with the
        /// optional head office and branch office filters written "{ AND ... }" by the legacy data layer. Not run: the list is paged on the server
        /// (D-07.5, TicketFetchPage).
        /// </summary>
        public const string TicketFetchAll = "SELECT TICKET_ID,HEAD_OFFICE_CODE,BRANCH_OFFICE_CODE,SUBJECT, " +
            "CASE WHEN STATUS=1 THEN 'Posted'" +
            "WHEN STATUS=2 THEN 'Completed'" +
            "WHEN STATUS=3 THEN 'Inprogress'" +
            "WHEN STATUS=4 THEN 'Clarification'" +
            "END as STATUS," +
            "DESCRIPTION,CASE WHEN PRIORITY=1 THEN 'High' " +
            "WHEN PRIORITY=2 THEN 'Medium' ELSE 'Low' END AS PRIORITY, " +
            "DATE_FORMAT(POSTED_DATE,'%b %d %Y %h:%i %p') AS POSTED_DATE, " +
            "DATE_FORMAT(COMPLETED_DATE,'%b %d %Y %h:%i %p') AS COMPLETED_DATE, " +
            "ATTACH_FILE_NAME,POSTED_BY,PHYSICAL_FILE_NAME, " +
            "REPLIED_TICKET_ID,USER_NAME FROM TROUBLE_TICKET WHERE REPLIED_TICKET_ID=0 " +
            "{ AND HEAD_OFFICE_CODE=@HEAD_OFFICE_CODE } { AND BRANCH_OFFICE_CODE=@BRANCH_OFFICE_CODE } ORDER BY TICKET_ID DESC";

        /// <summary>
        /// One page of the ticket list (D-07.5, server paging allowed by the owner): TicketFetchAll's rows and order (TICKET_ID DESC) with
        /// TicketListFilter, LIMIT @OFFSET, @PAGE_SIZE.
        /// </summary>
        public const string TicketFetchPage = TicketColumns + TicketListFilter + "ORDER BY TICKET_ID DESC LIMIT @OFFSET, @PAGE_SIZE";

        /// <summary>The number of tickets TicketListFilter matches, for the paging of TicketFetchPage.</summary>
        public const string TicketCount = "SELECT COUNT(*) FROM TROUBLE_TICKET " + TicketListFilter;

        /// <summary>TicketCount then TicketFetchPage in one round trip (read with IDapperHandler.QueryMultipleAsync: the total, then the page).</summary>
        public const string TicketCountAndPage = TicketCount + ";" + TicketFetchPage;

        /// <summary>
        /// One ticket (not a reply) with the columns of the list, for the Ticket Details page. Derived from the legacy TroubleTicket.FetchTicketById,
        /// whose select list is broken ("POSTED_BY POSTED_BY": REPLIED_TICKET_ID is returned under the alias POSTED_BY; reported) and has no status.
        /// </summary>
        public const string TicketFetchById = TicketColumns + "WHERE TICKET_ID=@TICKET_ID AND REPLIED_TICKET_ID=0";

        /// <summary>
        /// The existing reply query (legacy TroubleTicket.FetchReplies), kept for reference: the replies of one ticket. Not run: the replies of a
        /// whole page are read in one query (TicketFetchRepliesOfTickets), not one query per ticket (D-07.5).
        /// </summary>
        public const string TicketFetchReplies = "SELECT TICKET_ID,REPLIED_TICKET_ID, DATE_FORMAT(POSTED_DATE,'%b %d %Y %h:%i %p') AS REPLY_DATE,SUBJECT,DESCRIPTION,USER_NAME FROM TROUBLE_TICKET " +
            "WHERE REPLIED_TICKET_ID=@REPLIED_TICKET_ID";

        /// <summary>
        /// The replies of several tickets in one query (D-07.5), derived from TicketFetchReplies: the same columns (REPLY_DATE as POSTED_ON) plus
        /// POSTED_BY, which tells the page whose reply it is (edit and delete of one's own replies, D-07.3); oldest first, as the legacy showed them.
        /// </summary>
        public const string TicketFetchRepliesOfTickets = "SELECT TICKET_ID,REPLIED_TICKET_ID, DATE_FORMAT(POSTED_DATE,'%b %d %Y %h:%i %p') AS POSTED_ON,SUBJECT,DESCRIPTION,USER_NAME,POSTED_BY FROM TROUBLE_TICKET " +
            "WHERE REPLIED_TICKET_ID IN @TICKET_IDS ORDER BY TICKET_ID";

        /// <summary>
        /// The state of one row (a ticket or a reply) the write rules need: its parent (0 for a ticket), subject, priority, poster and status, and
        /// TICKET_STATUS, the status of the ticket the row belongs to (its own for a ticket, the parent's for a reply). AcMECloud's own query on
        /// the existing table.
        /// </summary>
        public const string TicketFetchState = "SELECT T.TICKET_ID,T.REPLIED_TICKET_ID,T.SUBJECT,T.PRIORITY,T.POSTED_BY,T.STATUS," +
            "IFNULL(P.STATUS,T.STATUS) AS TICKET_STATUS FROM TROUBLE_TICKET T " +
            "LEFT JOIN TROUBLE_TICKET P ON P.TICKET_ID=T.REPLIED_TICKET_ID AND T.REPLIED_TICKET_ID<>0 " +
            "WHERE T.TICKET_ID=@TICKET_ID";

        /// <summary>The head offices that have posted a ticket, for the head office filter of the list. AcMECloud's own query on the existing table.</summary>
        public const string TicketHeadOfficeFetch = "SELECT DISTINCT HEAD_OFFICE_CODE FROM TROUBLE_TICKET " +
            "WHERE REPLIED_TICKET_ID=0 AND HEAD_OFFICE_CODE IS NOT NULL AND HEAD_OFFICE_CODE<>'' ORDER BY HEAD_OFFICE_CODE";

        /// <summary>The existing insert (legacy TroubleTicket.Add), copied unchanged: a reply is a new row with REPLIED_TICKET_ID set.</summary>
        public const string TicketAdd = "INSERT INTO TROUBLE_TICKET (HEAD_OFFICE_CODE,BRANCH_OFFICE_CODE,SUBJECT,DESCRIPTION,PRIORITY,\n" +
            "POSTED_DATE,COMPLETED_DATE,ATTACH_FILE_NAME,POSTED_BY,REPLIED_TICKET_ID,USER_NAME,PHYSICAL_FILE_NAME,STATUS)\n" +
            "VALUES(@HEAD_OFFICE_CODE,@BRANCH_OFFICE_CODE,@SUBJECT,@DESCRIPTION,@PRIORITY,@POSTED_DATE,\n" +
            "@COMPLETED_DATE,@ATTACH_FILE_NAME,@POSTED_BY,@REPLIED_TICKET_ID,@USER_NAME,@PHYSICAL_FILE_NAME,@STATUS)";

        /// <summary>The existing update (legacy TroubleTicket.Update), copied unchanged: every column but STATUS.</summary>
        public const string TicketUpdate = "UPDATE TROUBLE_TICKET SET HEAD_OFFICE_CODE=@HEAD_OFFICE_CODE,BRANCH_OFFICE_CODE=@BRANCH_OFFICE_CODE,\n" +
            "SUBJECT=@SUBJECT,DESCRIPTION=@DESCRIPTION,PRIORITY=@PRIORITY,POSTED_DATE=@POSTED_DATE,\n" +
            "COMPLETED_DATE=@COMPLETED_DATE,ATTACH_FILE_NAME=@ATTACH_FILE_NAME,POSTED_BY=@POSTED_BY,\n" +
            "REPLIED_TICKET_ID=@REPLIED_TICKET_ID,USER_NAME=@USER_NAME,PHYSICAL_FILE_NAME=@PHYSICAL_FILE_NAME WHERE TICKET_ID=@TICKET_ID";

        /// <summary>The existing status update (legacy TroubleTicket.UpdateStatus), copied unchanged.</summary>
        public const string TicketUpdateStatus = "UPDATE TROUBLE_TICKET SET STATUS=@STATUS WHERE TICKET_ID=@TICKET_ID";

        /// <summary>The existing delete (legacy TroubleTicket.Delete), copied unchanged: the row only (a ticket's replies stay, as in the legacy).</summary>
        public const string TicketDelete = "DELETE FROM TROUBLE_TICKET WHERE TICKET_ID=@TICKET_ID";

        #endregion Ticket

        #region Access (the server-side right check, the same queries as the Auth service)

        /// <summary>
        /// AcMECloud's own common table expression (ADR-016), the same as the Auth service's: every active menu entry of a portal (PORTAL) with the
        /// role's effective ACCESS_LEVEL (0 Deny, 1 Read Only, 2 Read/Write) from acme_role_menu (no row = 0); a page under an inactive or Deny
        /// module is at 0; ALL_RIGHTS 1 gives level 2 everywhere.
        /// </summary>
        private const string MenuLevels = "WITH LV AS (" +
            "SELECT M.MENU_ID, M.PARENT_MENU_ID, M.MENU_CODE, M.TITLE, M.ROUTE_PATH, M.ICON, M.SORT_ORDER, " +
            "CASE WHEN @ALL_RIGHTS = 1 THEN 2 " +
            "WHEN M.PARENT_MENU_ID IS NULL THEN IFNULL(RM.ACCESS_LEVEL, 0) " +
            "WHEN P.MENU_ID IS NULL OR P.STATUS <> 1 OR IFNULL(RP.ACCESS_LEVEL, 0) = 0 THEN 0 " +
            "ELSE IFNULL(RM.ACCESS_LEVEL, 0) END AS ACCESS_LEVEL " +
            "FROM acme_menu M " +
            "LEFT JOIN acme_role_menu RM ON RM.MENU_ID = M.MENU_ID AND RM.ROLE_ID = @ROLE_ID " +
            "LEFT JOIN acme_menu P ON P.MENU_ID = M.PARENT_MENU_ID " +
            "LEFT JOIN acme_role_menu RP ON RP.MENU_ID = P.MENU_ID AND RP.ROLE_ID = @ROLE_ID " +
            "WHERE M.PORTAL = @PORTAL AND M.STATUS = 1) ";

        /// <summary>
        /// AcMECloud's own query (ADR-016), the same as the Auth service's: whether a role holds one right of a page (MENU_CODE). RIGHT_CODE equal to
        /// VIEW_RIGHT_CODE is held at an effective level of 1 or 2; any other right code when the page is at level 2 and the role is allowed that
        /// activity. The count is 1 or 0. Run with ALL_RIGHTS 0 (the Admin role is let through before).
        /// </summary>
        public const string MenuRightCheckByRole = MenuLevels +
            "SELECT CASE WHEN @RIGHT_CODE = @VIEW_RIGHT_CODE THEN " +
            "(SELECT COUNT(*) FROM LV L WHERE L.MENU_CODE = @MENU_CODE AND L.ROUTE_PATH IS NOT NULL AND L.ACCESS_LEVEL >= 1) " +
            "ELSE (SELECT COUNT(*) FROM LV L " +
            "JOIN acme_menu_right MR ON MR.MENU_ID = L.MENU_ID AND MR.STATUS = 1 AND MR.RIGHT_CODE = @RIGHT_CODE " +
            "JOIN acme_role_menu_right RMR ON RMR.MENU_RIGHT_ID = MR.MENU_RIGHT_ID AND RMR.ROLE_ID = @ROLE_ID " +
            "WHERE L.MENU_CODE = @MENU_CODE AND L.ROUTE_PATH IS NOT NULL AND L.ACCESS_LEVEL = 2) END";

        #endregion Access
    }
}
