namespace AcMECloud.Auth.Infrastructure.Repositories.Authentication
{
    /// <summary>
    /// The portal users of the existing admin_portal database (ADR-010), through the existing system's queries
    /// (QueryText.cs) and Dapper. Phase Admin 01 (Doc/Migration/Admin/01-SignIn). No password is ever returned: the queries select PASSWORD as
    /// the legacy does, but no result has a property for it.
    /// </summary>
    /// <param name="dapperHandler">Dapper on ConnectionStrings:ConnString (admin_portal).</param>
    public class PortalSignInUserSource(IDapperHandler dapperHandler): ISignInUserSource
    {
        #region GET Methods

        /// <summary>
        /// Finds the active portal user with this user name and encrypted password.
        /// </summary>
        /// <remarks>
        /// Purpose: Check the credentials of a sign-in.
        /// Request Flow: IAuthenticationService.SignInAsync() -> PortalSignInUserSource.FindByCredentialsAsync().
        /// Repository Interaction: QueryText.UserAuthenticate with USER_NAME (varchar 50), PASSWORD (varchar 250) and STATUS = 1 (DefaultNumber.One,
        /// active), as the legacy UserSystem.AuthenticateUser passes them.
        /// Response Details: The user with the single role of user_info (role name from user_role.USERROLE) and MustChangePassword when
        /// PASSWORD_STATUS is 0; null when no active user matches. The portal is set by the service.
        /// </remarks>
        /// <param name="userName">The user name as typed.</param>
        /// <param name="encryptedPassword">The password encrypted as the existing system stores it.</param>
        /// <returns>The user, or null.</returns>
        public async Task<SignInUserResult?> FindByCredentialsAsync(string userName, string encryptedPassword)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserName, userName, DbType.String, size: SsoColumnLengths.UserName);
            parameters.Add(Params.Common.Password, encryptedPassword, DbType.String, size: SsoColumnLengths.Password);
            parameters.Add(Params.Common.Status, (int)DefaultNumber.One, DbType.Int32);
            var row = await dapperHandler.QueryFirstOrDefaultAsync<PortalUserResult>(QueryText.UserAuthenticate, parameters);
            return row is null ? null : new SignInUserResult { UserId = row.UserId, UserName = row.UserName, FirstName = row.FirstName ?? string.Empty, LastName = row.LastName ?? string.Empty, Email = row.EmailId ?? string.Empty, RoleId = row.RoleId, RoleName = row.UserRole ?? string.Empty, MustChangePassword = row.PasswordStatus == (int)DefaultNumber.Zero, Roles = [new SessionRoleResult { RoleId = row.RoleId, RoleName = row.UserRole ?? string.Empty }], HeadOfficeCode = row.HeadOfficeCode ?? string.Empty, BranchCode = row.BranchCode ?? string.Empty };
        }

        /// <summary>
        /// Reads an active user afresh by identifier.
        /// </summary>
        /// <remarks>
        /// Purpose: Re-read the user and the role instead of trusting the token (role switch, Change Password).
        /// Request Flow: IAuthenticationService.SwitchRoleAsync() / ChangePasswordAsync() -> PortalSignInUserSource.GetByIdAsync().
        /// Repository Interaction: QueryText.UserFetch with USER_ID.
        /// Business Logic: A user whose STATUS is not 1 (DefaultNumber.One, active) is treated as not found, so a deactivated user cannot keep a session going.
        /// Response Details: The user with the single role of user_info, or null when there is no such active user. PASSWORD_STATUS is not read by this
        /// query, so MustChangePassword stays false.
        /// </remarks>
        /// <param name="userId">The identifier of the user.</param>
        /// <returns>The user, or null.</returns>
        public async Task<SignInUserResult?> GetByIdAsync(int userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            var row = await dapperHandler.QueryFirstOrDefaultAsync<PortalUserResult>(QueryText.UserFetch, parameters);
            return row is null || row.Status != (int)DefaultNumber.One ? null : new SignInUserResult { UserId = row.UserId, UserName = row.UserName, FirstName = row.FirstName ?? string.Empty, LastName = row.LastName ?? string.Empty, Email = row.EmailId ?? string.Empty, RoleId = row.RoleId, RoleName = row.UserRole ?? string.Empty, Roles = [new SessionRoleResult { RoleId = row.RoleId, RoleName = row.UserRole ?? string.Empty }], HeadOfficeCode = row.HeadOfficeCode ?? string.Empty, BranchCode = row.BranchCode ?? string.Empty };
        }

        /// <summary>
        /// Reads the menu entries of the admin portal a role may see.
        /// </summary>
        /// <remarks>
        /// Purpose: The menu sent with a session, from AcMECloud's menu tables (ADR-016).
        /// Repository Interaction: QueryText.MenuFetchByRole with PORTAL (the admin portal), ROLE_ID and ALL_RIGHTS; one query, the visibility is
        /// decided in SQL on the effective access levels (acme_role_menu): a page at Read Only or Read/Write, and a module at Read/Write with a page
        /// shown; the whole active menu with ALL_RIGHTS.
        /// Response Details: The entries ordered by SORT_ORDER then MENU_ID: KIND 1 a top-level entry, 2 a page under a module; ACCESS_RIGHT 1 at
        /// Read/Write, 2 at Read Only.
        /// </remarks>
        /// <param name="roleId">The identifier of the role.</param>
        /// <param name="allRights">True when the role holds every right (the Admin role): the whole active menu.</param>
        /// <returns>The menu entries the role may see.</returns>
        public async Task<List<SessionMenuEntryResult>> GetMenuAsync(int roleId, bool allRights)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Menu.Portal, AcmeMenuCodes.AdminPortal, DbType.Int32);
            parameters.Add(Params.Common.RoleId, roleId, DbType.Int32);
            parameters.Add(Params.Menu.AllRights, allRights ? (int)DefaultNumber.One : (int)DefaultNumber.Zero, DbType.Int32);
            var rows = await dapperHandler.QueryAsync<SessionMenuEntryResult>(QueryText.MenuFetchByRole, parameters);
            return [.. rows];
        }

        /// <summary>
        /// Reads the rights a role holds on the admin portal's menu.
        /// </summary>
        /// <remarks>
        /// Purpose: The rights sent with a session, from AcMECloud's menu tables (ADR-016).
        /// Repository Interaction: QueryText.MenuRightFetchCodesByRole with ROLE_ID, PORTAL (the admin portal), ALL_RIGHTS and VIEW_RIGHT_CODE; active
        /// menu entries and activities only.
        /// Response Details: The rights as menu code (ModuleCode) and right code (ActivityCode): View for every page shown (Read Only or Read/Write),
        /// then every allowed activity of a page at Read/Write.
        /// </remarks>
        /// <param name="roleId">The identifier of the role.</param>
        /// <param name="allRights">True when the role holds every right (the Admin role): every page and every activity.</param>
        /// <returns>The rights the role holds.</returns>
        public async Task<List<SessionRightResult>> GetRightsAsync(int roleId, bool allRights)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.RoleId, roleId, DbType.Int32);
            parameters.Add(Params.Menu.Portal, AcmeMenuCodes.AdminPortal, DbType.Int32);
            parameters.Add(Params.Menu.AllRights, allRights ? (int)DefaultNumber.One : (int)DefaultNumber.Zero, DbType.Int32);
            parameters.Add(Params.Menu.ViewRightCode, AcmeMenuCodes.ViewRightCode, DbType.String, size: SsoColumnLengths.RightCode);
            var rows = await dapperHandler.QueryAsync<SessionRightResult>(QueryText.MenuRightFetchCodesByRole, parameters);
            return [.. rows];
        }

        /// <summary>
        /// Finds the user of a forgot-password request.
        /// </summary>
        /// <remarks>
        /// Purpose: Check the user name and read where the confirmation code can be sent.
        /// Repository Interaction: QueryText.UserFetchUserId with USER_NAME (varchar 50).
        /// Response Details: The user's identifier, mobile number and e-mail address, or null.
        /// </remarks>
        /// <param name="userName">The user name as typed.</param>
        /// <returns>The user, or null.</returns>
        public async Task<ResetUserResult?> FindResetUserAsync(string userName)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserName, userName, DbType.String, size: SsoColumnLengths.UserName);
            return await dapperHandler.QueryFirstOrDefaultAsync<ResetUserResult>(QueryText.UserFetchUserId, parameters);
        }

        /// <summary>
        /// Tells whether an encrypted password is the user's current one.
        /// </summary>
        /// <remarks>
        /// Purpose: The current-password check of Change Password.
        /// Repository Interaction: QueryText.UserCheckOldPassword with PASSWORD and USER_ID.
        /// Response Details: True when a row matches.
        /// </remarks>
        /// <param name="userId">The identifier of the signed-in user.</param>
        /// <param name="encryptedPassword">The current password, encrypted.</param>
        /// <returns>True when it is the user's password.</returns>
        public async Task<bool> IsCurrentPasswordAsync(int userId, string encryptedPassword)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.Password, encryptedPassword, DbType.String, size: SsoColumnLengths.Password);
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            int? matchedUserId = await dapperHandler.QueryFirstOrDefaultAsync<int?>(QueryText.UserCheckOldPassword, parameters);
            return matchedUserId.HasValue;
        }

        #endregion GET Methods

        #region PUT Methods

        /// <summary>
        /// Sets a user's password by identifier and marks it as set by the user.
        /// </summary>
        /// <remarks>
        /// Purpose: Change Password (and the forced change after sign-in), and the last step of Forgot Password (by the USER_ID of the user name).
        /// Repository Interaction: QueryText.UserResetPassword with PASSWORD, PASSWORD_STATUS = 1 (DefaultNumber.One, the legacy
        /// ResetPassword.ResetPassword) and USER_ID.
        /// Response Details: The number of rows changed.
        /// </remarks>
        /// <param name="userId">The identifier of the signed-in user.</param>
        /// <param name="encryptedPassword">The new password, encrypted.</param>
        /// <returns>The number of rows changed.</returns>
        public async Task<int> UpdatePasswordAsync(int userId, string encryptedPassword)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.Password, encryptedPassword, DbType.String, size: SsoColumnLengths.Password);
            parameters.Add(Params.Common.PasswordStatus, (int)DefaultNumber.One, DbType.Int32);
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.UserResetPassword, parameters);
        }

        #endregion PUT Methods
    }
}
