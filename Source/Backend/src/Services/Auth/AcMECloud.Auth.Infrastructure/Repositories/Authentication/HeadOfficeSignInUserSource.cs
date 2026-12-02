namespace AcMECloud.Auth.Infrastructure.Repositories.Authentication
{
    /// <summary>
    /// The sign-in users of one head office (phase HeadOffice 01, ADR-020, ADR-022): its users, roles and legacy rights in its own database
    /// (sdbinm, ...), and the head-office menu of admin_portal (acme_menu PORTAL 1 with the per-code rules). Made per request by
    /// HeadOfficeSignInSourceFactory for one resolved head office, never shared between head offices; the existing user queries are the same
    /// ones the admin portal uses, run on the head office's database.
    /// </summary>
    /// <param name="headOfficeHandler">The Dapper handler of the head office's own database.</param>
    /// <param name="portalHandler">The Dapper handler of admin_portal (the head-office menu and its rules).</param>
    /// <param name="headOfficeCode">The resolved head-office code (lower case), the organization of every user this source returns.</param>
    public class HeadOfficeSignInUserSource(IDapperHandler headOfficeHandler, IDapperHandler portalHandler, string headOfficeCode): ISignInUserSource
    {
        #region GET Methods

        /// <summary>
        /// Finds the active user of the head office with this user name and encrypted password.
        /// </summary>
        /// <remarks>
        /// Runs the existing QueryText.UserAuthenticate on the head office's database with STATUS = 1 (DefaultNumber.One), as the legacy
        /// UserSystem.AuthenticateUser does with DataBaseType.HeadOffice. The organization of the user is the resolved head-office code (as the
        /// legacy session takes it from the sign-in, not from user_info.HEAD_OFFICE_CODE); the branch code is the user's, so the caller can tell a
        /// branch user. The password is never mapped.
        /// </remarks>
        /// <param name="userName">The user name as typed.</param>
        /// <param name="encryptedPassword">The password in the existing system's encryption.</param>
        /// <returns>The user, or null.</returns>
        public async Task<SignInUserResult?> FindByCredentialsAsync(string userName, string encryptedPassword)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserName, userName, DbType.String, size: SsoColumnLengths.UserName);
            parameters.Add(Params.Common.Password, encryptedPassword, DbType.String, size: SsoColumnLengths.Password);
            parameters.Add(Params.Common.Status, (int)DefaultNumber.One, DbType.Int32);
            var row = await headOfficeHandler.QueryFirstOrDefaultAsync<PortalUserResult>(QueryText.UserAuthenticate, parameters);
            return row is null ? null : new SignInUserResult { UserId = row.UserId, UserName = row.UserName, FirstName = row.FirstName ?? string.Empty, LastName = row.LastName ?? string.Empty, Email = row.EmailId ?? string.Empty, RoleId = row.RoleId, RoleName = row.UserRole ?? string.Empty, MustChangePassword = row.PasswordStatus == (int)DefaultNumber.Zero, Roles = [new SessionRoleResult { RoleId = row.RoleId, RoleName = row.UserRole ?? string.Empty }], HeadOfficeCode = headOfficeCode, BranchCode = row.BranchCode ?? string.Empty };
        }

        /// <summary>
        /// Reads an active head-office user of this head office by identifier.
        /// </summary>
        /// <remarks>
        /// Runs the existing QueryText.UserFetch on the head office's database. An unknown or inactive user (STATUS other than 1) gives null; so does
        /// a user with a branch code (a branch user never has a head-office session). The organization is the resolved head-office code.
        /// </remarks>
        /// <param name="userId">user_info.USER_ID in the head office's database.</param>
        /// <returns>The user, or null.</returns>
        public async Task<SignInUserResult?> GetByIdAsync(int userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            var row = await headOfficeHandler.QueryFirstOrDefaultAsync<PortalUserResult>(QueryText.UserFetch, parameters);
            return row is null || row.Status != (int)DefaultNumber.One || !string.IsNullOrEmpty(row.BranchCode) ? null : new SignInUserResult { UserId = row.UserId, UserName = row.UserName, FirstName = row.FirstName ?? string.Empty, LastName = row.LastName ?? string.Empty, Email = row.EmailId ?? string.Empty, RoleId = row.RoleId, RoleName = row.UserRole ?? string.Empty, Roles = [new SessionRoleResult { RoleId = row.RoleId, RoleName = row.UserRole ?? string.Empty }], HeadOfficeCode = headOfficeCode, BranchCode = string.Empty };
        }

        /// <summary>
        /// Reads the head-office menu this head office's role sees.
        /// </summary>
        /// <remarks>
        /// Business Logic (ADR-022, legacy HomeLoginMaster.Master.cs):
        /// 1. QueryText.HeadOfficeMenuFetch on admin_portal: the PORTAL 1 entries left by the per-code rules of acme_menu_visibility for this code
        ///    (the rules apply to every role, as in the legacy mnuTop_MenuItemDataBound).
        /// 2. allRights (legacy roles 1 Admin and 2 BranchAdmin, mnuTop_DataBound): every entry left, as it is.
        /// 3. Any other role: the existing Rights.FetchUserRightsForMenu on the head office's database (ACCESSIBILITY 1), then the legacy
        ///    IsValidUserAndAllowedMenu: an entry without an ActivityCode is allowed; an entry whose ModuleCode / ActivityCode has no page-level
        ///    (TYPE 0) row is hidden; one whose row is allowed is shown; otherwise it is shown when any task-level (TYPE 1) activity of its module is
        ///    allowed. A folder (no route) is shown when one of its children is shown or its own code is allowed (legacy CheckUserRights). The
        ///    entries are judged from the deepest level up, so a folder sees its children's outcome.
        /// The session entry: FeatureId MENU_ID, ParentId, KIND 1 for a top-level entry and 2 below it, AccessRight 1 (the legacy has no
        /// read-only level).
        /// </remarks>
        /// <param name="roleId">The role's USERROLE_ID in the head office's database.</param>
        /// <param name="allRights">True for the legacy roles 1 and 2, which skip the rights check.</param>
        /// <returns>The menu entries, top-level first, in the legacy order.</returns>
        public async Task<List<SessionMenuEntryResult>> GetMenuAsync(int roleId, bool allRights)
        {
            var menuParameters = new DynamicParameters();
            menuParameters.Add(Params.Menu.Portal, AcmeMenuCodes.HeadOfficePortal, DbType.Int32);
            menuParameters.Add(Params.Common.HeadOfficeCode, headOfficeCode.ToUpperInvariant(), DbType.String, size: SsoColumnLengths.UserHeadOfficeCode);
            var rows = (await portalHandler.QueryAsync<HeadOfficeMenuRowResult>(QueryText.HeadOfficeMenuFetch, menuParameters)).ToList();
            var visible = new HashSet<int>();
            if (allRights)
            {
                visible.UnionWith(rows.Select(row => row.MenuId));
            }
            else
            {
                var rightParameters = new DynamicParameters();
                rightParameters.Add(Params.Common.RoleId, roleId, DbType.Int32);
                rightParameters.Add(Params.Common.Accessibility, AcmeMenuCodes.HeadOfficeAccessibility, DbType.Int32);
                var rights = (await headOfficeHandler.QueryAsync<LegacyRightResult>(QueryText.RightsFetchUserRightsForMenu, rightParameters)).ToList();
                foreach (var row in rows.OrderByDescending(entry => entry.Depth))
                {
                    var pageRow = rights.FirstOrDefault(right => right.Type == AcmeMenuCodes.LegacyPageRightType && string.Equals(right.ModuleCode, row.LegacyModuleCode, StringComparison.OrdinalIgnoreCase) && string.Equals(right.ActivityCode, row.LegacyActivityCode, StringComparison.OrdinalIgnoreCase));
                    bool allowed = string.IsNullOrEmpty(row.LegacyActivityCode)
                        || (pageRow is not null && (string.Equals(pageRow.UserRights, AcmeMenuCodes.LegacyRightAllowed, StringComparison.Ordinal)
                            || rights.Any(right => right.Type == AcmeMenuCodes.LegacyTaskRightType && string.Equals(right.ModuleCode, row.LegacyModuleCode, StringComparison.OrdinalIgnoreCase) && string.Equals(right.UserRights, AcmeMenuCodes.LegacyRightAllowed, StringComparison.Ordinal))));
                    if (allowed || (row.RoutePath is null && rows.Any(child => child.ParentMenuId == row.MenuId && visible.Contains(child.MenuId))))
                    {
                        visible.Add(row.MenuId);
                    }
                }
            }

            return [.. rows.Where(row => visible.Contains(row.MenuId)).Select(row => new SessionMenuEntryResult { FeatureId = row.MenuId, ParentId = row.ParentMenuId, Title = row.Title, Kind = row.ParentMenuId is null ? (int)DefaultNumber.One : (int)DefaultNumber.Two, RoutePath = row.RoutePath, Icon = row.Icon, SortOrder = row.SortOrder, AccessRight = (int)DefaultNumber.One })];
        }

        /// <summary>
        /// Reads the legacy rights this head office's role holds.
        /// </summary>
        /// <remarks>
        /// Empty for allRights (the legacy roles 1 and 2 hold everything; the session says so with AllRights). Otherwise every activity the existing
        /// Rights.FetchUserRightsForMenu (head office's database, ACCESSIBILITY 1) gives USER_RIGHTS "true", as its legacy ModuleCode / ActivityCode.
        /// </remarks>
        /// <param name="roleId">The role's USERROLE_ID in the head office's database.</param>
        /// <param name="allRights">True for the legacy roles 1 and 2.</param>
        /// <returns>The allowed activities.</returns>
        public async Task<List<SessionRightResult>> GetRightsAsync(int roleId, bool allRights)
        {
            if (allRights)
            {
                return [];
            }

            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.RoleId, roleId, DbType.Int32);
            parameters.Add(Params.Common.Accessibility, AcmeMenuCodes.HeadOfficeAccessibility, DbType.Int32);
            var rows = await headOfficeHandler.QueryAsync<LegacyRightResult>(QueryText.RightsFetchUserRightsForMenu, parameters);
            return [.. rows.Where(row => string.Equals(row.UserRights, AcmeMenuCodes.LegacyRightAllowed, StringComparison.Ordinal)).Select(row => new SessionRightResult { ModuleCode = row.ModuleCode, ActivityCode = row.ActivityCode })];
        }

        /// <summary>
        /// Finds a forgot-password user of this head office (not used in phase HeadOffice 01: the head-office forgot password is a later phase).
        /// </summary>
        /// <remarks>
        /// Runs the existing QueryText.UserFetchUserId on the head office's database.
        /// </remarks>
        /// <param name="userName">The user name.</param>
        /// <returns>The user, or null.</returns>
        public async Task<ResetUserResult?> FindResetUserAsync(string userName)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserName, userName, DbType.String, size: SsoColumnLengths.UserName);
            return await headOfficeHandler.QueryFirstOrDefaultAsync<ResetUserResult>(QueryText.UserFetchUserId, parameters);
        }

        /// <summary>
        /// Checks the current password of a user of this head office (Change Password).
        /// </summary>
        /// <remarks>
        /// Runs the existing QueryText.UserCheckOldPassword on the head office's database, as the legacy ChangePassword.aspx does with the session's
        /// database.
        /// </remarks>
        /// <param name="userId">user_info.USER_ID in the head office's database.</param>
        /// <param name="encryptedPassword">The current password in the existing system's encryption.</param>
        /// <returns>True when it matches.</returns>
        public async Task<bool> IsCurrentPasswordAsync(int userId, string encryptedPassword)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.Password, encryptedPassword, DbType.String, size: SsoColumnLengths.Password);
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            int? matchedUserId = await headOfficeHandler.QueryFirstOrDefaultAsync<int?>(QueryText.UserCheckOldPassword, parameters);
            return matchedUserId.HasValue;
        }

        #endregion GET Methods

        #region PUT Methods

        /// <summary>
        /// Stores a new password of a user of this head office with PASSWORD_STATUS = 1.
        /// </summary>
        /// <remarks>
        /// Runs the existing QueryText.UserResetPassword on the head office's database (the dedicated account holds UPDATE on PASSWORD and
        /// PASSWORD_STATUS only).
        /// </remarks>
        /// <param name="userId">user_info.USER_ID in the head office's database.</param>
        /// <param name="encryptedPassword">The new password in the existing system's encryption.</param>
        /// <returns>The number of rows changed.</returns>
        public async Task<int> UpdatePasswordAsync(int userId, string encryptedPassword)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.Password, encryptedPassword, DbType.String, size: SsoColumnLengths.Password);
            parameters.Add(Params.Common.PasswordStatus, (int)DefaultNumber.One, DbType.Int32);
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            return await headOfficeHandler.ExecuteAsync(QueryText.UserResetPassword, parameters);
        }

        #endregion PUT Methods
    }
}
