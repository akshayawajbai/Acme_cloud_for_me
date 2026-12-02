namespace AcMECloud.Administration.Infrastructure.Repositories.Access
{
    /// <summary>
    /// The data of the server-side access check, through QueryText.cs and Dapper on admin_portal: the
    /// right of a role from AcMECloud's menu tables (ADR-016); the user comes from the session. Phase Admin 07.
    /// </summary>
    /// <param name="dapperHandler">Dapper on ConnectionStrings:ConnString (admin_portal).</param>
    public class AccessRightRepository(IDapperHandler dapperHandler): IAccessRightRepository
    {
        #region GET Methods

        /// <summary>
        /// Tells whether a role holds a right on the admin portal's menu.
        /// </summary>
        /// <remarks>
        /// Purpose: The server-side right check of an action for a role other than Admin (the Admin bypass is the service's).
        /// Repository Interaction: QueryText.MenuRightCheckByRole with ROLE_ID, PORTAL (the admin portal), ALL_RIGHTS 0, VIEW_RIGHT_CODE, MENU_CODE
        /// and RIGHT_CODE.
        /// Business Logic: View is held when the page's effective access level is Read Only or Read/Write; any other right code when the page is at
        /// Read/Write and the role is allowed that activity.
        /// Response Details: True when the role holds the right.
        /// </remarks>
        /// <param name="roleId">The role.</param>
        /// <param name="moduleCode">The menu code (acme_menu.MENU_CODE).</param>
        /// <param name="activityCode">The right code (acme_menu_right.RIGHT_CODE).</param>
        /// <returns>True when the role holds the right.</returns>
        public async Task<bool> HasRoleRightAsync(int roleId, string moduleCode, string activityCode)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Menu.RoleId, roleId, DbType.Int32);
            parameters.Add(Params.Menu.Portal, TicketCodes.AdminPortal, DbType.Int32);
            parameters.Add(Params.Menu.AllRights, (int)DefaultNumber.Zero, DbType.Int32);
            parameters.Add(Params.Menu.ViewRightCode, TicketCodes.ViewRightCode, DbType.String, size: TicketColumnLengths.RightCode);
            parameters.Add(Params.Menu.MenuCode, moduleCode, DbType.String, size: TicketColumnLengths.MenuCode);
            parameters.Add(Params.Menu.RightCode, activityCode, DbType.String, size: TicketColumnLengths.RightCode);
            long count = await dapperHandler.ExecuteScalarAsync<long>(QueryText.MenuRightCheckByRole, parameters);
            return count > 0;
        }

        #endregion GET Methods
    }
}
