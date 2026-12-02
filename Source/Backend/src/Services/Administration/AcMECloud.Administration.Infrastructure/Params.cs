namespace AcMECloud.Administration.Infrastructure
{
    /// <summary>
    /// SQL parameter names of the Administration microservice: the only place they are written. The names of the QueryText statements are the existing
    /// columns (the legacy "?NAME" parameters); a stored procedure's are copied exactly as it declares them. Nested classes per controller, like the
    /// message catalog: Common (shared), Ticket (TicketController), Menu (the access check).
    /// </summary>
    public static class Params
    {
        /// <summary>
        /// Parameters shared by every controller: the action and paging parameters of a stored procedure, and the user and role of the access check.
        /// </summary>
        public static class Common
        {
            /// <summary>The action the stored procedure performs; pass a DefaultNumber member.</summary>
            public const string ActionId = "p_action_id";

            /// <summary>The page to return, starting at 1 (PagedQueryDTO.PageNumber), for a stored procedure.</summary>
            public const string PageNumber = "p_page_number";

            /// <summary>The number of rows in a page (PagedQueryDTO.PageSize), for a stored procedure.</summary>
            public const string PageSize = "p_page_size";

            /// <summary>The search text, or NULL for no search (PagedQueryDTO.Search), for a stored procedure.</summary>
            public const string Search = "p_search";

            /// <summary>The sort column name, matched against a whitelist in the procedure (PagedQueryDTO.SortBy).</summary>
            public const string SortBy = "p_sort_by";

            /// <summary>True to sort descending (PagedQueryDTO.SortDescending), for a stored procedure.</summary>
            public const string SortDescending = "p_sort_descending";
        }

        /// <summary>
        /// Parameters of TicketController (trouble_ticket of admin_portal, legacy TroubleTicketSQL.cs): the existing column names.
        /// </summary>
        public static class Ticket
        {
            /// <summary>trouble_ticket.TICKET_ID.</summary>
            public const string TicketId = "TICKET_ID";

            /// <summary>trouble_ticket.HEAD_OFFICE_CODE (varchar 7).</summary>
            public const string HeadOfficeCode = "HEAD_OFFICE_CODE";

            /// <summary>trouble_ticket.BRANCH_OFFICE_CODE (varchar 14).</summary>
            public const string BranchOfficeCode = "BRANCH_OFFICE_CODE";

            /// <summary>trouble_ticket.SUBJECT (varchar 250).</summary>
            public const string Subject = "SUBJECT";

            /// <summary>trouble_ticket.DESCRIPTION (varchar 1000).</summary>
            public const string Description = "DESCRIPTION";

            /// <summary>trouble_ticket.PRIORITY (1 High, 2 Medium, 3 Low).</summary>
            public const string Priority = "PRIORITY";

            /// <summary>trouble_ticket.POSTED_DATE.</summary>
            public const string PostedDate = "POSTED_DATE";

            /// <summary>trouble_ticket.COMPLETED_DATE.</summary>
            public const string CompletedDate = "COMPLETED_DATE";

            /// <summary>trouble_ticket.ATTACH_FILE_NAME (varchar 100).</summary>
            public const string AttachFileName = "ATTACH_FILE_NAME";

            /// <summary>trouble_ticket.POSTED_BY (user_info.USER_ID of the poster).</summary>
            public const string PostedBy = "POSTED_BY";

            /// <summary>trouble_ticket.REPLIED_TICKET_ID (0 for a ticket, the ticket's TICKET_ID for a reply).</summary>
            public const string RepliedTicketId = "REPLIED_TICKET_ID";

            /// <summary>trouble_ticket.USER_NAME (varchar 45).</summary>
            public const string UserName = "USER_NAME";

            /// <summary>trouble_ticket.PHYSICAL_FILE_NAME (varchar 45).</summary>
            public const string PhysicalFileName = "PHYSICAL_FILE_NAME";

            /// <summary>trouble_ticket.STATUS (1 Posted, 2 Completed, 3 In Progress, 4 Clarification; 0 on a reply).</summary>
            public const string Status = "STATUS";

            /// <summary>The search text of the ticket list, or NULL for no search.</summary>
            public const string Search = "SEARCH";

            /// <summary>The number of rows skipped before the page (LIMIT offset).</summary>
            public const string Offset = "OFFSET";

            /// <summary>The number of rows in the page (LIMIT count).</summary>
            public const string PageSize = "PAGE_SIZE";

            /// <summary>The TICKET_ID values whose replies are read in one query (expanded by Dapper into an IN list).</summary>
            public const string TicketIds = "TICKET_IDS";
        }

        /// <summary>
        /// Parameters of AcMECloud's menu queries (ADR-016), the same names as in the Auth service.
        /// </summary>
        public static class Menu
        {
            /// <summary>user_role.USERROLE_ID of the session role (QueryText.MenuRightCheckByRole).</summary>
            public const string RoleId = "ROLE_ID";

            /// <summary>acme_menu.PORTAL (0 the admin portal).</summary>
            public const string Portal = "PORTAL";

            /// <summary>1 when the role holds every right (the Admin role), else 0.</summary>
            public const string AllRights = "ALL_RIGHTS";

            /// <summary>The right code of opening a page (View).</summary>
            public const string ViewRightCode = "VIEW_RIGHT_CODE";

            /// <summary>acme_menu.MENU_CODE (varchar 60).</summary>
            public const string MenuCode = "MENU_CODE";

            /// <summary>acme_menu_right.RIGHT_CODE (varchar 45).</summary>
            public const string RightCode = "RIGHT_CODE";
        }
    }
}
