namespace AcMECloud.Auth.Infrastructure
{
    /// <summary>
    /// Parameter names of the Auth microservice (MySQL 8, database admin_portal), used by the SQL texts (QueryText.cs) and the stored procedures
    /// (StoredProcedure.cs). Only parameter names live here: no SQL text, no procedure names.
    /// The names are grouped in nested static classes, the way the message catalog groups its texts:
    /// - Common: the parameters every procedure of every controller of this service can take (ActionId and the paging parameters), and any
    ///   parameter that two or more controllers of this service use. Use it as Params.Common.ActionId.
    /// - One class per API controller, named like the controller without the Controller suffix (User for UserController), that holds the
    ///   parameters only that controller's procedures take. Use it as Params.User.BranchCode. Add a class when a controller is added.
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
    /// parameters.Add(Params.User.BranchCode, branchCode, DbType.String); // Params.User.BranchCode is "BRANCH_CODE"
    /// </code>
    /// </example>
    public static class Params
    {
        /// <summary>
        /// Parameters shared by every controller of the Auth microservice: the action selector and the server-side list parameters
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

            /// <summary>user_info.USER_NAME (varchar 50).</summary>
            public const string UserName = "USER_NAME";

            /// <summary>user_info.PASSWORD (varchar 250), always the encrypted value (ILegacyPasswordCipher), never the password as typed.</summary>
            public const string Password = "PASSWORD";

            /// <summary>user_info.STATUS (1 active, 0 inactive).</summary>
            public const string Status = "STATUS";

            /// <summary>user_info.USER_ID.</summary>
            public const string UserId = "USER_ID";

            /// <summary>user_info.PASSWORD_STATUS (0 must change the password, 1 password set by the user).</summary>
            public const string PasswordStatus = "PASSWORD_STATUS";

            /// <summary>rights_user.ROLE_ID and user_info.ROLE_ID.</summary>
            public const string RoleId = "ROLE_ID";

            /// <summary>rights_activities.ACCESSIBILITY and user_role.ACCESSIBILITY (0 both / portal, 1 head office, 2 branch office).</summary>
            public const string Accessibility = "ACCESSIBILITY";

            /// <summary>head_office.HEAD_OFFICE_CODE (varchar 6) and user_info.HEAD_OFFICE_CODE (varchar 7).</summary>
            public const string HeadOfficeCode = "HEAD_OFFICE_CODE";

            /// <summary>user_info.FIRSTNAME (varchar 50).</summary>
            public const string FirstName = "FIRSTNAME";

            /// <summary>user_info.LASTNAME (varchar 50).</summary>
            public const string LastName = "LASTNAME";

            /// <summary>user_info.ADDRESS (varchar 250).</summary>
            public const string Address = "ADDRESS";

            /// <summary>user_info.CONTACT_NO (varchar 15).</summary>
            public const string ContactNo = "CONTACT_NO";

            /// <summary>user_info.EMAIL_ID (varchar 250).</summary>
            public const string EmailId = "EMAIL_ID";

            /// <summary>user_info.NOTES (varchar 250).</summary>
            public const string Notes = "NOTES";

            /// <summary>user_info.PLACE (varchar 50).</summary>
            public const string Place = "PLACE";

            /// <summary>user_info.CITY (varchar 50).</summary>
            public const string City = "CITY";

            /// <summary>user_info.COUNTRY_CODE (varchar 5).</summary>
            public const string CountryCode = "COUNTRY_CODE";

            /// <summary>user_role.USERROLE_ID.</summary>
            public const string UserRoleId = "USERROLE_ID";
        }

        /// <summary>
        /// Parameters of the AuthenticationController queries that no other controller uses (phase Admin 01). Every parameter its queries take
        /// (USER_NAME, PASSWORD, STATUS, USER_ID, PASSWORD_STATUS, ROLE_ID, ACCESSIBILITY, HEAD_OFFICE_CODE) is also used by the controllers of
        /// phase Admin 02, so each is declared once in Common.
        /// </summary>
        public static class Authentication
        {
        }

        /// <summary>
        /// Parameters of the UserController queries that no other controller uses (Bosco.SQL UserSQL.cs, ?NAME in the legacy text, @NAME in
        /// QueryText.cs). Phase Admin 02.
        /// </summary>
        public static class User
        {
            /// <summary>user_info.CREATEDBY (the USER_ID of the user who added, or last edited, the user).</summary>
            public const string CreatedBy = "CREATEDBY";

            /// <summary>user_info.USER_TYPE (the legacy writes 0 for a user it adds).</summary>
            public const string UserType = "USER_TYPE";

            /// <summary>user_info.BRANCH_CODE (varchar 15; empty for a portal user).</summary>
            public const string BranchCode = "BRANCH_CODE";
        }

        /// <summary>
        /// Parameters of the RoleController queries that no other controller uses (Bosco.SQL UserRoleSQL.cs). Phase Admin 02.
        /// </summary>
        public static class Role
        {
            /// <summary>user_role.USERROLE (varchar 50), the role name.</summary>
            public const string UserRole = "USERROLE";
        }

        /// <summary>
        /// Parameters of the UserRightsController queries that no other controller uses. Its queries are AcMECloud's menu queries, whose
        /// parameters the session and the access check share, so they are declared once in Menu.
        /// </summary>
        public static class UserRights
        {
        }

        /// <summary>
        /// Parameters of AcMECloud's own menu queries (ADR-016: acme_menu, acme_menu_right, acme_role_menu, acme_role_menu_right), used by the session menu and
        /// rights, the access check and the User Rights page.
        /// </summary>
        public static class Menu
        {
            /// <summary>acme_menu.PORTAL (0 the admin portal, 1 Head Office, 2 Branch Office).</summary>
            public const string Portal = "PORTAL";

            /// <summary>1 when the role holds every right (the Admin role), else 0.</summary>
            public const string AllRights = "ALL_RIGHTS";

            /// <summary>The right code of opening a page (View): held at an effective access level of 1 or 2.</summary>
            public const string ViewRightCode = "VIEW_RIGHT_CODE";

            /// <summary>acme_menu.MENU_CODE (varchar 60).</summary>
            public const string MenuCode = "MENU_CODE";

            /// <summary>acme_menu_right.RIGHT_CODE (varchar 45).</summary>
            public const string RightCode = "RIGHT_CODE";

            /// <summary>The list of acme_menu_right.MENU_RIGHT_ID to give a role (Dapper expands IN @MENU_RIGHT_IDS).</summary>
            public const string MenuRightIds = "MENU_RIGHT_IDS";

            /// <summary>The list of acme_menu.MENU_ID a role gets at Read/Write, level 2 (Dapper expands IN @READ_WRITE_MENU_IDS).</summary>
            public const string ReadWriteMenuIds = "READ_WRITE_MENU_IDS";

            /// <summary>The list of acme_menu.MENU_ID a role gets at Read Only, level 1 (Dapper expands IN @READ_ONLY_MENU_IDS).</summary>
            public const string ReadOnlyMenuIds = "READ_ONLY_MENU_IDS";

            /// <summary>acme_role_menu.CREATED_BY and acme_role_menu_right.CREATED_BY (the USER_ID of the signed-in user who saves).</summary>
            public const string CreatedBy = "CREATED_BY";
        }
    }
}
