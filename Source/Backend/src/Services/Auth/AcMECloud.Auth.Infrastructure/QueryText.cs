namespace AcMECloud.Auth.Infrastructure
{
    /// <summary>
    /// Raw SQL texts of the Auth microservice (MySQL 8, database admin_portal), for statements that are not a stored procedure.
    /// A repository runs them through IDapperHandler (AcMECloud.Persistence.Handlers); EF Core (AcMECloudSsoDbContext) is the other way to the same tables.
    /// Rules:
    /// - A text is a query of the existing system copied unchanged (or one the phase document in Doc/Migration asks for), against the existing
    ///   tables, views and columns of admin_portal under their existing names; never a database prefix (the connection selects the database).
    /// - Every value is a named parameter (@name), never concatenated into the text. If the existing query concatenated a value, the value becomes
    ///   a parameter with no other change to what the query does, and the case is reported to the owner.
    /// - Parameter names are the constants of Params.cs (without the @); stored procedure names are the constants of StoredProcedure.cs.
    /// - One constant per query, named {Feature}{Purpose} (for example AppUserGetByStatus), with the feature's XML doc.
    /// - The result columns map by name to the PascalCase properties of the result class
    ///   (DapperHandler turns on MatchNamesWithUnderscores, so app_user_name fills AppUserName).
    /// - A missing table or column, or a slow query, is reported to the owner, never fixed here; each query used is recorded in
    ///   .claude/architecture/Auth/database.md.
    /// </summary>
    /// <example>
    /// <code>
    /// // illustrative: the real text is the existing system's query, with its existing table and column names
    /// public const string AppUserGetByStatus = "SELECT app_user_id, app_user_name, status FROM app_user WHERE status = @STATUS";
    /// // in the repository (Params.Common.Status is "STATUS"):
    /// var parameters = new DynamicParameters();
    /// parameters.Add(Params.Common.Status, "Open", DbType.String);
    /// await dapperHandler.QueryAsync&lt;AppUserResult&gt;(QueryText.AppUserGetByStatus, parameters);
    /// </code>
    /// </example>
    public static class QueryText
    {
        /// <summary>
        /// The existing sign-in query (Bosco.SQL UserSQL.cs, SQLCommand.User.Authenticate), copied unchanged except: the legacy column
        /// '...' AS DATABASE_NAME, a hard-coded connection string with credentials, is not copied (reported to the owner, phase Admin 01); and the
        /// legacy ?NAME placeholders, which the legacy pasted as text (IsDirectReplaceParameter), are bound parameters @NAME. PASSWORD is selected
        /// as in the legacy but never mapped to a result.
        /// </summary>
        public const string UserAuthenticate = "SELECT UI.USER_ID, UI.USER_NAME, UI.FIRSTNAME, UI.LASTNAME, UI.ADDRESS,UI.PASSWORD, " +
            "UI.EMAIL_ID, UI.CONTACT_NO, UI.ROLE_ID, UR.USERROLE, " +
            "UI.USER_TYPE, UI.BRANCH_CODE,UI.HEAD_OFFICE_CODE, 1 AS ADMIN_USER,UI.PASSWORD_STATUS,BR.BRANCH_OFFICE_NAME " +
            "FROM USER_INFO UI " +
            "LEFT JOIN USER_ROLE UR ON UI.ROLE_ID = UR.USERROLE_ID " +
            "LEFT JOIN BRANCH_OFFICE BR ON UI.BRANCH_CODE=BR.BRANCH_OFFICE_CODE " +
            "WHERE UI.USER_NAME = @USER_NAME " +
            "AND UI.PASSWORD = @PASSWORD AND UI.STATUS = @STATUS;";

        /// <summary>
        /// The existing user read by identifier (Bosco.SQL UserSQL.cs, SQLCommand.User.Fetch), copied unchanged (?USER_ID as @USER_ID).
        /// PASSWORD is selected as in the legacy but never mapped to a result.
        /// </summary>
        public const string UserFetch = "SELECT USER_ID,FIRSTNAME,LASTNAME, USER_NAME, PASSWORD, ADDRESS, " +
            "CONTACT_NO,EMAIL_ID,ROLE_ID,NOTES,STATUS,PLACE,CITY,HEAD_OFFICE_CODE,BRANCH_CODE," +
            "CASE WHEN STATUS=1 THEN 'Active' ELSE 'Inactive' END AS USERSTATUS,(SELECT USERROLE FROM USER_ROLE WHERE USERROLE_ID= ROLE_ID) AS " +
            "'USERROLE',COUNTRY_CODE FROM USER_INFO " +
            "WHERE USER_ID=@USER_ID";

        /// <summary>The existing forgot-password user lookup (Bosco.SQL UserSQL.cs, SQLCommand.User.FetchUserId), copied unchanged.</summary>
        public const string UserFetchUserId = "SELECT USER_ID,CONTACT_NO,EMAIL_ID FROM USER_INFO WHERE USER_NAME=@USER_NAME AND STATUS<>0";

        /// <summary>The existing current-password check of Change Password (Bosco.SQL UserSQL.cs, SQLCommand.User.CheckOldPassword), copied unchanged.</summary>
        public const string UserCheckOldPassword = "SELECT USER_ID FROM USER_INFO WHERE PASSWORD=@PASSWORD AND  USER_ID=@USER_ID";

        /// <summary>
        /// The existing Change Password update (Bosco.SQL UserSQL.cs, SQLCommand.User.ResetPassword), copied unchanged. Also used by the last step of
        /// Forgot Password, by the USER_ID of the user name, instead of the legacy SQLCommand.User.ResetPasswordByUserName (same change, one row by
        /// key; phase Admin 01, reported to the owner).
        /// </summary>
        public const string UserResetPassword = "UPDATE  USER_INFO SET PASSWORD=@PASSWORD,PASSWORD_STATUS=@PASSWORD_STATUS WHERE USER_ID=@USER_ID";

        /// <summary>
        /// The existing user list (Bosco.SQL UserSQL.cs, SQLCommand.User.FetchAll), phase Admin 02. The legacy ran it with IsDirectReplaceParameter
        /// (the values pasted into the text): here CREATEDBY and BRANCH_CODE are bound parameters (reported to the owner). The legacy text holds the
        /// optional block "{ AND BRANCH_CODE=?BRANCH_CODE }"; UserSystem.FetchUserDetail always passes BRANCH_CODE (the empty branch code of a portal
        /// user), so the legacy SQLParser keeps the block and the text here is the block kept. The query does not page (reported); the column
        /// aliases with spaces ('Contact No', 'Branch Office', 'Head Office') are read by name in the repository (UserListColumns).
        /// </summary>
        public const string UserFetchAll = "SELECT Branch_code as 'Branch Office', concat(cast(USER_ID as char),',',cast(STATUS as char)) AS USER_ID,concat(Firstname,' ',LASTNAME) As Name,USER_NAME As Username, " +
            "(SELECT USERROLE FROM USER_ROLE WHERE USERROLE_ID= ROLE_ID) AS 'Role',Head_office_code as 'Head Office', " +
            "CONTACT_NO as 'Contact No',replace(EMAIL_ID,',',', ') as 'Email',CASE WHEN STATUS=1 THEN 'Active' ELSE 'Inactive' END AS Status " +
            "FROM USER_INFO  WHERE CREATEDBY IN(@CREATEDBY)  AND BRANCH_CODE=@BRANCH_CODE  ORDER BY USER_NAME ASC";

        /// <summary>
        /// The existing user name check of the user form (Bosco.SQL UserSQL.cs, SQLCommand.User.FetchUserByHeadOffice), copied unchanged. PASSWORD is
        /// selected as in the legacy but never mapped to a result.
        /// </summary>
        public const string UserFetchUserByHeadOffice = "SELECT USER_NAME,PASSWORD,EMAIL_ID,HEAD_OFFICE_CODE FROM USER_INFO WHERE USER_NAME=@USER_NAME";

        /// <summary>The existing user insert (Bosco.SQL UserSQL.cs, SQLCommand.User.Add), copied unchanged (the 17 columns of the legacy).</summary>
        public const string UserAdd = "INSERT INTO USER_INFO " +
            "(FIRSTNAME,LASTNAME,CREATEDBY,USER_NAME,PASSWORD,ADDRESS,CONTACT_NO,EMAIL_ID,ROLE_ID,NOTES,STATUS,PLACE,CITY,USER_TYPE,BRANCH_CODE,HEAD_OFFICE_CODE,COUNTRY_CODE)" +
            " VALUES(@FIRSTNAME,@LASTNAME,@CREATEDBY,@USER_NAME,@PASSWORD,@ADDRESS,@CONTACT_NO,@EMAIL_ID,@ROLE_ID,@NOTES,@STATUS,@PLACE,@CITY,@USER_TYPE,@BRANCH_CODE,@HEAD_OFFICE_CODE,@COUNTRY_CODE);";

        /// <summary>The existing user update (Bosco.SQL UserSQL.cs, SQLCommand.User.Update), copied unchanged; it also writes CREATEDBY, as the legacy does.</summary>
        public const string UserUpdate = "UPDATE USER_INFO " +
            "SET " +
            "FIRSTNAME=@FIRSTNAME," +
            "LASTNAME=@LASTNAME," +
            "CREATEDBY=@CREATEDBY," +
            "USER_NAME=@USER_NAME," +
            "ADDRESS=@ADDRESS," +
            "CONTACT_NO=@CONTACT_NO," +
            "EMAIL_ID=@EMAIL_ID," +
            "ROLE_ID=@ROLE_ID," +
            "NOTES=@NOTES ," +
            "PLACE=@PLACE, " +
            "CITY=@CITY, " +
            "COUNTRY_CODE=@COUNTRY_CODE " +
            "WHERE USER_ID=@USER_ID";

        /// <summary>The existing own-profile update (Bosco.SQL UserSQL.cs, SQLCommand.User.Profile), copied unchanged.</summary>
        public const string UserProfile = "UPDATE USER_INFO " +
            "SET " +
            "FIRSTNAME=@FIRSTNAME," +
            "LASTNAME=@LASTNAME," +
            "ADDRESS=@ADDRESS," +
            "CONTACT_NO=@CONTACT_NO," +
            "EMAIL_ID=@EMAIL_ID," +
            "NOTES=@NOTES ," +
            "PLACE=@PLACE, " +
            "COUNTRY_CODE=@COUNTRY_CODE, " +
            "CITY=@CITY " +
            "WHERE USER_ID=@USER_ID";

        /// <summary>The existing activate / deactivate (Bosco.SQL UserSQL.cs, SQLCommand.User.UpdateUserStatus), copied unchanged.</summary>
        public const string UserUpdateUserStatus = "UPDATE USER_INFO " +
            "SET " +
            "STATUS=@STATUS " +
            "WHERE USER_ID=@USER_ID";

        /// <summary>The existing user delete (Bosco.SQL UserSQL.cs, SQLCommand.User.Delete), copied unchanged.</summary>
        public const string UserDelete = "DELETE FROM USER_INFO WHERE USER_ID=@USER_ID;";

        /// <summary>
        /// The existing role list (Bosco.SQL UserRoleSQL.cs, SQLCommand.UserRole.FetchAll). The legacy text holds the optional block
        /// "{ OR ACCESSIBILITY=?ACCESSIBILITY }"; for a portal user UserRoleSystem.FetchUserRoleDetails passes no ACCESSIBILITY (it is 0), so the
        /// legacy SQLParser drops the block and the text here is the block dropped, as the legacy runs it.
        /// </summary>
        public const string UserRoleFetchAll = "SELECT USERROLE_ID,USERROLE AS Name FROM USER_ROLE " +
            "WHERE USERROLE IS NOT NULL AND ACCESSIBILITY=0   ORDER BY USERROLE ASC";

        /// <summary>The existing role read by identifier (Bosco.SQL UserRoleSQL.cs, SQLCommand.UserRole.Fetch), copied unchanged.</summary>
        public const string UserRoleFetch = " SELECT " +
            " USERROLE_ID, " +
            " USERROLE " +
            " FROM " +
            " USER_ROLE" +
            " WHERE USERROLE_ID=@USERROLE_ID ";

        /// <summary>The existing roles of the user form (Bosco.SQL UserRoleSQL.cs, SQLCommand.UserRole.FetchRole), copied unchanged: every role of the accessibility except the caller's own.</summary>
        public const string UserRoleFetchRole = "SELECT USERROLE_ID,USERROLE  FROM  USER_ROLE WHERE USERROLE_ID<>@USERROLE_ID AND ACCESSIBILITY=@ACCESSIBILITY";

        /// <summary>The existing role insert (Bosco.SQL UserRoleSQL.cs, SQLCommand.UserRole.Add), copied unchanged.</summary>
        public const string UserRoleAdd = " INSERT INTO USER_ROLE ( " +
            " USERROLE,ACCESSIBILITY)" +
            " VALUES(@USERROLE,@ACCESSIBILITY)";

        /// <summary>The existing role rename (Bosco.SQL UserRoleSQL.cs, SQLCommand.UserRole.Edit), copied unchanged.</summary>
        public const string UserRoleEdit = " UPDATE USER_ROLE SET " +
            " USERROLE=@USERROLE" +
            " WHERE USERROLE_ID=@USERROLE_ID";

        /// <summary>The existing role delete (Bosco.SQL UserRoleSQL.cs, SQLCommand.UserRole.Delete), copied unchanged.</summary>
        public const string UserRoleDelete = "DELETE FROM USER_ROLE WHERE USERROLE_ID=@USERROLE_ID";

        /// <summary>
        /// The existing roles of the User Rights tree (Bosco.SQL RightsSQL.cs, SQLCommand.Rights.FetchRoleType). The legacy text holds the optional
        /// block "{ WHERE ACCESSIBILITY=?ACCESSIBILITY }"; RightSystem.GetUsersType always passes ACCESSIBILITY (0 for a portal user), so the legacy
        /// SQLParser keeps the block and the text here is the block kept.
        /// </summary>
        public const string RightsFetchRoleType = "SELECT USERROLE_ID , USERROLE " +
            "FROM USER_ROLE  WHERE ACCESSIBILITY=@ACCESSIBILITY  " +
            "ORDER BY USERROLE";

        /// <summary>
        /// AcMECloud's own common table expression (ADR-016, owner decision 2026-11-27: Module > Sub Module > Activity): every active menu entry of
        /// a portal (PORTAL) with the role's effective ACCESS_LEVEL (0 Deny, 1 Read Only, 2 Read/Write) from acme_role_menu (no row = 0). A module
        /// (a top-level entry) has its own level; a page under a module has its own level, or 0 when its module is inactive or at level 0.
        /// ALL_RIGHTS 1 (the Admin role) gives level 2 everywhere. The queries below start with it.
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
        /// AcMECloud's own query (ADR-016): the menu entries of a portal a role sees, for the session menu. A page (an entry with a route) is seen at
        /// an effective level of 1 or 2; a module (an entry without a route) is seen at level 2 when one of its pages is seen. KIND is 1 for a
        /// top-level entry and 2 for a page under a module; ACCESS_RIGHT is 1 at level 2 (can change) and 2 at level 1 (view only).
        /// </summary>
        public const string MenuFetchByRole = MenuLevels +
            "SELECT L.MENU_ID AS FEATURE_ID, L.PARENT_MENU_ID AS PARENT_ID, L.TITLE, " +
            "CASE WHEN L.PARENT_MENU_ID IS NULL THEN 1 ELSE 2 END AS KIND, " +
            "L.ROUTE_PATH, L.ICON, L.SORT_ORDER, " +
            "CASE WHEN L.ACCESS_LEVEL = 2 THEN 1 ELSE 2 END AS ACCESS_RIGHT " +
            "FROM LV L " +
            "WHERE (L.ROUTE_PATH IS NOT NULL AND L.ACCESS_LEVEL >= 1) " +
            "OR (L.ROUTE_PATH IS NULL AND L.ACCESS_LEVEL = 2 AND EXISTS (SELECT 1 FROM LV C " +
            "WHERE C.PARENT_MENU_ID = L.MENU_ID AND C.ROUTE_PATH IS NOT NULL AND C.ACCESS_LEVEL >= 1)) " +
            "ORDER BY L.SORT_ORDER, L.MENU_ID";

        /// <summary>
        /// AcMECloud's own query (ADR-016): the session rights of a role as menu code and right code: VIEW_RIGHT_CODE for every page it sees
        /// (effective level 1 or 2), then every activity it is allowed (an acme_role_menu_right row, or ALL_RIGHTS 1) on a page at level 2.
        /// </summary>
        public const string MenuRightFetchCodesByRole = MenuLevels +
            "SELECT L.MENU_CODE AS MODULE_CODE, @VIEW_RIGHT_CODE AS ACTIVITY_CODE, L.SORT_ORDER AS MENU_ORDER, 0 AS RIGHT_ORDER " +
            "FROM LV L " +
            "WHERE L.ROUTE_PATH IS NOT NULL AND L.ACCESS_LEVEL >= 1 " +
            "UNION ALL " +
            "SELECT L.MENU_CODE, MR.RIGHT_CODE, L.SORT_ORDER, MR.SORT_ORDER " +
            "FROM LV L " +
            "JOIN acme_menu_right MR ON MR.MENU_ID = L.MENU_ID AND MR.STATUS = 1 " +
            "WHERE L.ROUTE_PATH IS NOT NULL AND L.ACCESS_LEVEL = 2 AND (@ALL_RIGHTS = 1 OR EXISTS (SELECT 1 FROM acme_role_menu_right RMR " +
            "WHERE RMR.MENU_RIGHT_ID = MR.MENU_RIGHT_ID AND RMR.ROLE_ID = @ROLE_ID)) " +
            "ORDER BY MENU_ORDER, RIGHT_ORDER";

        /// <summary>
        /// AcMECloud's own query (ADR-016): whether a role holds one right of a page (MENU_CODE): RIGHT_CODE equal to VIEW_RIGHT_CODE is held at an
        /// effective level of 1 or 2; any other right code is held when the page is at level 2 and the role is allowed that activity. The count is
        /// 1 or 0 (unique menu code per portal, unique right code per page). Run with ALL_RIGHTS 0 (the Admin role is let through before).
        /// </summary>
        public const string MenuRightCheckByRole = MenuLevels +
            "SELECT CASE WHEN @RIGHT_CODE = @VIEW_RIGHT_CODE THEN " +
            "(SELECT COUNT(*) FROM LV L WHERE L.MENU_CODE = @MENU_CODE AND L.ROUTE_PATH IS NOT NULL AND L.ACCESS_LEVEL >= 1) " +
            "ELSE (SELECT COUNT(*) FROM LV L " +
            "JOIN acme_menu_right MR ON MR.MENU_ID = L.MENU_ID AND MR.STATUS = 1 AND MR.RIGHT_CODE = @RIGHT_CODE " +
            "JOIN acme_role_menu_right RMR ON RMR.MENU_RIGHT_ID = MR.MENU_RIGHT_ID AND RMR.ROLE_ID = @ROLE_ID " +
            "WHERE L.MENU_CODE = @MENU_CODE AND L.ROUTE_PATH IS NOT NULL AND L.ACCESS_LEVEL = 2) END";

        /// <summary>
        /// AcMECloud's own query (ADR-016): the active menu entries of a portal (modules and pages, with the route that tells a page from a module),
        /// for the User Rights tree and the check of a save.
        /// </summary>
        public const string MenuFetchAll = "SELECT MENU_ID, PARENT_MENU_ID, MENU_CODE, TITLE, ICON, ROUTE_PATH, SORT_ORDER " +
            "FROM acme_menu " +
            "WHERE PORTAL = @PORTAL AND STATUS = 1 " +
            "ORDER BY SORT_ORDER, MENU_ID";

        /// <summary>
        /// AcMECloud's own query (ADR-016): the active activities of the active pages of a portal, for the User Rights tree and the check of a save.
        /// </summary>
        public const string MenuRightFetchAll = "SELECT MR.MENU_RIGHT_ID, MR.MENU_ID, MR.RIGHT_CODE, MR.TITLE, MR.SORT_ORDER " +
            "FROM acme_menu_right MR " +
            "JOIN acme_menu M ON M.MENU_ID = MR.MENU_ID AND M.STATUS = 1 " +
            "WHERE M.PORTAL = @PORTAL AND MR.STATUS = 1 " +
            "ORDER BY M.SORT_ORDER, M.MENU_ID, MR.SORT_ORDER";

        /// <summary>
        /// AcMECloud's own query (ADR-016): the access levels a role has on the menu entries of a portal (its acme_role_menu rows), for the User
        /// Rights page.
        /// </summary>
        public const string RoleMenuFetchByRole = "SELECT RM.MENU_ID, RM.ACCESS_LEVEL " +
            "FROM acme_role_menu RM " +
            "JOIN acme_menu M ON M.MENU_ID = RM.MENU_ID " +
            "WHERE RM.ROLE_ID = @ROLE_ID AND M.PORTAL = @PORTAL " +
            "ORDER BY RM.MENU_ID";

        /// <summary>
        /// AcMECloud's own query (ADR-016): the activities a role is allowed on the pages of a portal (its acme_role_menu_right rows), for the User
        /// Rights page.
        /// </summary>
        public const string MenuRightFetchIdsByRole = "SELECT RMR.MENU_RIGHT_ID " +
            "FROM acme_role_menu_right RMR " +
            "JOIN acme_menu_right MR ON MR.MENU_RIGHT_ID = RMR.MENU_RIGHT_ID " +
            "JOIN acme_menu M ON M.MENU_ID = MR.MENU_ID " +
            "WHERE RMR.ROLE_ID = @ROLE_ID AND M.PORTAL = @PORTAL " +
            "ORDER BY RMR.MENU_RIGHT_ID";

        /// <summary>
        /// AcMECloud's own statement (ADR-016): replaces the rights of a role on a portal in one transaction. It removes the role's activity rows
        /// and access-level rows of the portal, then adds the access levels (READ_WRITE_MENU_IDS at level 2, READ_ONLY_MENU_IDS at level 1; Deny
        /// needs no row) and the allowed activities (MENU_RIGHT_IDS), each with CREATED_BY. Dapper expands every list (an empty list adds none). One
        /// batch, so the role is never left with half its rights.
        /// </summary>
        public const string RoleMenuRightReplace = "START TRANSACTION; " +
            "DELETE RMR FROM acme_role_menu_right RMR " +
            "JOIN acme_menu_right MR ON MR.MENU_RIGHT_ID = RMR.MENU_RIGHT_ID " +
            "JOIN acme_menu M ON M.MENU_ID = MR.MENU_ID " +
            "WHERE RMR.ROLE_ID = @ROLE_ID AND M.PORTAL = @PORTAL; " +
            "DELETE RM FROM acme_role_menu RM " +
            "JOIN acme_menu M ON M.MENU_ID = RM.MENU_ID " +
            "WHERE RM.ROLE_ID = @ROLE_ID AND M.PORTAL = @PORTAL; " +
            "INSERT INTO acme_role_menu (ROLE_ID, MENU_ID, ACCESS_LEVEL, CREATED_BY) " +
            "SELECT @ROLE_ID, M.MENU_ID, CASE WHEN M.MENU_ID IN @READ_WRITE_MENU_IDS THEN 2 ELSE 1 END, @CREATED_BY " +
            "FROM acme_menu M " +
            "WHERE M.PORTAL = @PORTAL AND M.STATUS = 1 AND (M.MENU_ID IN @READ_WRITE_MENU_IDS OR M.MENU_ID IN @READ_ONLY_MENU_IDS); " +
            "INSERT INTO acme_role_menu_right (ROLE_ID, MENU_RIGHT_ID, CREATED_BY) " +
            "SELECT @ROLE_ID, MR.MENU_RIGHT_ID, @CREATED_BY " +
            "FROM acme_menu_right MR " +
            "JOIN acme_menu M ON M.MENU_ID = MR.MENU_ID AND M.STATUS = 1 " +
            "WHERE M.PORTAL = @PORTAL AND MR.STATUS = 1 AND MR.MENU_RIGHT_ID IN @MENU_RIGHT_IDS; " +
            "COMMIT;";

        /// <summary>The existing head office read by code (Bosco.SQL HeadOfficeSQL.cs, SQLCommand.HeadOffice.FetchByCode), copied unchanged.</summary>
        public const string HeadOfficeFetchByCode = "SELECT " +
            "HEAD_OFFICE_CODE, " +
            "HEAD_OFFICE_NAME, " +
            "TYPE_ID, " +
            "BELONGSTO," +
            "DESIGNATION," +
            "ORG_MAIL_ID," +
            "INCHARGE_NAME," +
            "ADDRESS," +
            "MOBILE_NO," +
            "COUNTRY_CODE," +
            "PHONE_NO," +
            "COUNTRY_ID," +
            "STATE_ID," +
            "PINCODE," +
            "SR_INCHARGE_NAME," +
            "SR_MOBILE_NO," +
            "SR_MAIL_ID," +
            "STATUS," +
            "SR_PHONE_NO,USER_CREATED_STATUS," +
            "CITY" +
            " FROM " +
            "HEAD_OFFICE  WHERE HEAD_OFFICE_CODE=@HEAD_OFFICE_CODE ";

        /// <summary>
        /// The existing head-office database lookup (Bosco.SQL HeadOfficeSQL.cs, SQLCommand.HeadOffice.FetchDatabase, the query the legacy builds
        /// the head-office connection with), on admin_portal, phase HeadOffice 01. Copied unchanged except: the columns HOST_NAME, USERNAME,
        /// PASSWORD and the concatenated DB_CONNECTION (which carries the plain-text database password) are not copied, because AcMECloud takes the
        /// server and account from its own settings, never from head_office (ADR-020, reported to the owner in the phase document); and ?NAME is
        /// the bound parameter @NAME.
        /// </summary>
        public const string HeadOfficeFetchDatabase = "SELECT HEAD_OFFICE_ID, HEAD_OFFICE_CODE, " +
            "HEAD_OFFICE_NAME, DB_NAME " +
            "FROM HEAD_OFFICE " +
            "WHERE HEAD_OFFICE_CODE = @HEAD_OFFICE_CODE";

        /// <summary>
        /// The existing menu rights of a role (Bosco.SQL RightsSQL.cs, SQLCommand.Rights.FetchUserRightsForMenu), on the head-office database,
        /// phase HeadOffice 01: every activity of rights_activities with USER_RIGHTS 'true' when rights_user allows it to the role. Copied
        /// unchanged (?NAME as @NAME). The legacy text holds the optional block "{ ,?ACCESSIBILITY) }"; the legacy HomeLoginMaster.LoadUserRights
        /// always passes ACCESSIBILITY (1 for a head-office user), so the legacy SQLParser keeps the block and the text here is the block kept.
        /// The ACCESSIBILITY filter sits in the join, as in the legacy.
        /// </summary>
        public const string RightsFetchUserRightsForMenu = "SELECT RA.MODULE_CODE, RA.ACTIVITY_CODE, RA.TYPE, " +
            "CASE WHEN IFNULL(RU.ALLOW,0)=0 THEN 'false' ELSE 'true' END AS USER_RIGHTS " +
            "FROM RIGHTS_ACTIVITIES RA " +
            "LEFT JOIN RIGHTS_USER RU ON (RA.MODULE_CODE=RU.MODULE_CODE " +
            "AND RA.ACTIVITY_CODE = RU.ACTIVITY_CODE AND RU.ROLE_ID=@ROLE_ID AND " +
            "RA.ACCESSIBILITY IN(0 ,@ACCESSIBILITY) )";

        /// <summary>
        /// AcMECloud's own query (ADR-022): the head-office menu (acme_menu, PORTAL) one head office sees, after the legacy per-code rules of
        /// acme_menu_visibility. A rule matches the head office when its code (HEAD_OFFICE_CODE, upper case) is in HEAD_OFFICE_CODES or its first
        /// three letters in HEAD_OFFICE_PREFIXES, and it is not in EXCEPT_HEAD_OFFICE_CODES; EFFECT 0 hides the entry when the rule matches,
        /// EFFECT 1 hides it when the rule does not match. A hidden entry hides everything under it (the recursion starts from the top-level entries
        /// and never descends into a hidden one). Active entries only, with their legacy codes and depth (1 for a top-level entry).
        /// </summary>
        public const string HeadOfficeMenuFetch = "WITH RECURSIVE HS AS (" +
            "SELECT V.MENU_ID FROM acme_menu_visibility V " +
            "WHERE (V.EFFECT = 0 AND (FIND_IN_SET(@HEAD_OFFICE_CODE, IFNULL(V.HEAD_OFFICE_CODES, '')) > 0 OR FIND_IN_SET(LEFT(@HEAD_OFFICE_CODE, 3), IFNULL(V.HEAD_OFFICE_PREFIXES, '')) > 0) " +
            "AND FIND_IN_SET(@HEAD_OFFICE_CODE, IFNULL(V.EXCEPT_HEAD_OFFICE_CODES, '')) = 0) " +
            "OR (V.EFFECT = 1 AND NOT ((FIND_IN_SET(@HEAD_OFFICE_CODE, IFNULL(V.HEAD_OFFICE_CODES, '')) > 0 OR FIND_IN_SET(LEFT(@HEAD_OFFICE_CODE, 3), IFNULL(V.HEAD_OFFICE_PREFIXES, '')) > 0) " +
            "AND FIND_IN_SET(@HEAD_OFFICE_CODE, IFNULL(V.EXCEPT_HEAD_OFFICE_CODES, '')) = 0))), " +
            "T AS (" +
            "SELECT M.MENU_ID, M.PARENT_MENU_ID, M.MENU_CODE, M.TITLE, M.ROUTE_PATH, M.ICON, M.SORT_ORDER, M.LEGACY_MODULE_CODE, M.LEGACY_ACTIVITY_CODE, 1 AS DEPTH " +
            "FROM acme_menu M WHERE M.PORTAL = @PORTAL AND M.STATUS = 1 AND M.PARENT_MENU_ID IS NULL AND M.MENU_ID NOT IN (SELECT MENU_ID FROM HS) " +
            "UNION ALL " +
            "SELECT M.MENU_ID, M.PARENT_MENU_ID, M.MENU_CODE, M.TITLE, M.ROUTE_PATH, M.ICON, M.SORT_ORDER, M.LEGACY_MODULE_CODE, M.LEGACY_ACTIVITY_CODE, T.DEPTH + 1 " +
            "FROM acme_menu M JOIN T ON M.PARENT_MENU_ID = T.MENU_ID WHERE M.STATUS = 1 AND M.MENU_ID NOT IN (SELECT MENU_ID FROM HS)) " +
            "SELECT MENU_ID, PARENT_MENU_ID, MENU_CODE, TITLE, ROUTE_PATH, ICON, SORT_ORDER, LEGACY_MODULE_CODE, LEGACY_ACTIVITY_CODE, DEPTH " +
            "FROM T ORDER BY DEPTH, SORT_ORDER, MENU_ID";
    }
}
