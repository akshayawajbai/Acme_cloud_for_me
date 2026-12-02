namespace AcMECloud.Auth.Infrastructure.Repositories.UserRights
{
    /// <summary>
    /// The rights per role of the admin portal, through QueryText.cs and Dapper on admin_portal: the roles from the existing user_role (legacy
    /// Rights.FetchRoleType), the menu, its rights and the rights a role holds from AcMECloud's menu tables (ADR-016: acme_menu, acme_menu_right,
    /// acme_role_menu_right). Phase Admin 02, reworked for the dynamic menu.
    /// </summary>
    /// <param name="dapperHandler">Dapper on ConnectionStrings:ConnString (admin_portal).</param>
    public class UserRightsRepository(IDapperHandler dapperHandler): IUserRightsRepository
    {
        #region GET Methods

        /// <summary>
        /// Lists the roles whose rights can be set.
        /// </summary>
        /// <remarks>
        /// Purpose: The role list of the User Rights page (legacy UserRights.aspx FillTreeView).
        /// Repository Interaction: QueryText.RightsFetchRoleType (legacy Rights.FetchRoleType) with ACCESSIBILITY 0: the Admin role (ACCESSIBILITY 1)
        /// is not listed, as in the legacy.
        /// Response Details: The roles ordered by name.
        /// </remarks>
        /// <returns>The roles.</returns>
        public async Task<List<RoleResult>> GetRightsRolesAsync()
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.Accessibility, (int)DefaultNumber.Zero, DbType.Int32);
            var rows = await dapperHandler.QueryAsync<UserRoleRowResult>(QueryText.RightsFetchRoleType, parameters);
            return [.. rows.Select(row => new RoleResult { RoleId = row.UserRoleId, RoleName = row.UserRole ?? string.Empty })];
        }

        /// <summary>
        /// Reads the admin portal's menu and its rights.
        /// </summary>
        /// <remarks>
        /// Purpose: The tree of the User Rights page, and the list a save is checked against.
        /// Repository Interaction: QueryText.MenuFetchAll and QueryText.MenuRightFetchAll with PORTAL (the admin portal); active entries only. Two
        /// small reads (19 entries and 33 rights today).
        /// Response Details: The menu entries and their rights, in their order.
        /// </remarks>
        /// <returns>The menu and its rights.</returns>
        public async Task<MenuRightsResult> GetMenuRightsAsync()
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Menu.Portal, AcmeMenuCodes.AdminPortal, DbType.Int32);
            var menus = await dapperHandler.QueryAsync<MenuNodeResult>(QueryText.MenuFetchAll, parameters);
            var rights = await dapperHandler.QueryAsync<MenuRightResult>(QueryText.MenuRightFetchAll, parameters);
            return new MenuRightsResult { Menus = [.. menus], Rights = [.. rights] };
        }

        /// <summary>
        /// Reads the rights a role has.
        /// </summary>
        /// <remarks>
        /// Purpose: The choices of the User Rights page for the selected role.
        /// Repository Interaction: QueryText.RoleMenuFetchByRole (its acme_role_menu rows) and QueryText.MenuRightFetchIdsByRole (its
        /// acme_role_menu_right rows), both with ROLE_ID and PORTAL (the admin portal).
        /// Response Details: The access levels by menu and the activity identifiers, ascending.
        /// </remarks>
        /// <param name="roleId">The role.</param>
        /// <returns>The access levels and the activity identifiers.</returns>
        public async Task<RoleRightsResult> GetRightsByRoleAsync(int roleId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.RoleId, roleId, DbType.Int32);
            parameters.Add(Params.Menu.Portal, AcmeMenuCodes.AdminPortal, DbType.Int32);
            var menus = await dapperHandler.QueryAsync<RoleMenuAccessResult>(QueryText.RoleMenuFetchByRole, parameters);
            var rightIds = await dapperHandler.QueryAsync<int>(QueryText.MenuRightFetchIdsByRole, parameters);
            return new RoleRightsResult { Menus = [.. menus], MenuRightIds = [.. rightIds] };
        }

        #endregion GET Methods

        #region PUT Methods

        /// <summary>
        /// Replaces the access levels and the allowed activities of a role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save of the User Rights page.
        /// Repository Interaction: QueryText.RoleMenuRightReplace (one batch in one transaction: delete the role's rows of the admin portal, insert the
        /// access levels and the activities) with ROLE_ID, PORTAL, READ_WRITE_MENU_IDS, READ_ONLY_MENU_IDS, MENU_RIGHT_IDS (lists Dapper expands)
        /// and CREATED_BY.
        /// Business Logic: The menus are split by level: Read/Write and Read Only get a row; Deny needs none.
        /// Response Details: The number of rows deleted and added together.
        /// </remarks>
        /// <param name="input">The role, its access levels and its activities (already checked by the service).</param>
        /// <param name="createdBy">The signed-in user who saves (UserContextData.UserId).</param>
        /// <returns>The number of rows changed.</returns>
        public async Task<int> ReplaceRoleRightsAsync(RoleRightsDTO input, int createdBy)
        {
            ArgumentNullException.ThrowIfNull(input);
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.RoleId, input.RoleId, DbType.Int32);
            parameters.Add(Params.Menu.Portal, AcmeMenuCodes.AdminPortal, DbType.Int32);
            parameters.Add(Params.Menu.ReadWriteMenuIds, input.Menus.Where(menu => menu.AccessLevel == AcmeMenuCodes.AccessReadWrite).Select(menu => menu.MenuId).ToList());
            parameters.Add(Params.Menu.ReadOnlyMenuIds, input.Menus.Where(menu => menu.AccessLevel == AcmeMenuCodes.AccessReadOnly).Select(menu => menu.MenuId).ToList());
            parameters.Add(Params.Menu.MenuRightIds, input.MenuRightIds);
            parameters.Add(Params.Menu.CreatedBy, createdBy, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.RoleMenuRightReplace, parameters);
        }

        #endregion PUT Methods
    }
}
