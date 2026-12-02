namespace AcMECloud.Auth.Infrastructure.Repositories.Access
{
    /// <summary>
    /// The data of the server-side access check, through QueryText.cs and Dapper on admin_portal: the caller from the existing user_info, the
    /// right from AcMECloud's menu tables (ADR-016). Phase Admin 02.
    /// </summary>
    /// <param name="dapperHandler">Dapper on ConnectionStrings:ConnString (admin_portal).</param>
    public class AccessRightRepository(IDapperHandler dapperHandler): IAccessRightRepository
    {
        #region GET Methods

        /// <summary>
        /// Reads the signed-in user's current row.
        /// </summary>
        /// <remarks>
        /// Purpose: Re-read the role and the status instead of trusting the token.
        /// Repository Interaction: QueryText.UserFetch (legacy User.Fetch) with USER_ID; only USER_ID, ROLE_ID and STATUS are mapped (never PASSWORD).
        /// Response Details: The row, or null.
        /// </remarks>
        /// <param name="userId">The identifier of the signed-in user.</param>
        /// <returns>The user's identifier, role and status, or null.</returns>
        public async Task<CallerResult?> GetCallerAsync(int userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            return await dapperHandler.QueryFirstOrDefaultAsync<CallerResult>(QueryText.UserFetch, parameters);
        }

        /// <summary>
        /// Tells whether a role holds a right on the admin portal's menu.
        /// </summary>
        /// <remarks>
        /// Purpose: The server-side right check of an action for a role other than Admin (the Admin bypass is the service's), on AcMECloud's menu
        /// tables (ADR-016).
        /// Repository Interaction: QueryText.MenuRightCheckByRole with ROLE_ID, PORTAL (the admin portal), ALL_RIGHTS 0, VIEW_RIGHT_CODE, MENU_CODE
        /// (varchar 60) and RIGHT_CODE (varchar 45); active menu entries and activities only.
        /// Business Logic: View is held when the page's effective access level is Read Only or Read/Write; any other right code when the page is at
        /// Read/Write and the role is allowed that activity.
        /// Response Details: True when the role holds the right.
        /// </remarks>
        /// <param name="roleId">The role.</param>
        /// <param name="moduleCode">The menu code (acme_menu.MENU_CODE), for example "User.Users".</param>
        /// <param name="activityCode">The right code (acme_menu_right.RIGHT_CODE), for example "Add".</param>
        /// <returns>True when the role holds the right.</returns>
        public async Task<bool> HasRoleRightAsync(int roleId, string moduleCode, string activityCode)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.RoleId, roleId, DbType.Int32);
            parameters.Add(Params.Menu.Portal, AcmeMenuCodes.AdminPortal, DbType.Int32);
            parameters.Add(Params.Menu.AllRights, (int)DefaultNumber.Zero, DbType.Int32);
            parameters.Add(Params.Menu.ViewRightCode, AcmeMenuCodes.ViewRightCode, DbType.String, size: SsoColumnLengths.RightCode);
            parameters.Add(Params.Menu.MenuCode, moduleCode, DbType.String, size: SsoColumnLengths.MenuCode);
            parameters.Add(Params.Menu.RightCode, activityCode, DbType.String, size: SsoColumnLengths.RightCode);
            long count = await dapperHandler.ExecuteScalarAsync<long>(QueryText.MenuRightCheckByRole, parameters);
            return count > 0;
        }

        #endregion GET Methods
    }
}
