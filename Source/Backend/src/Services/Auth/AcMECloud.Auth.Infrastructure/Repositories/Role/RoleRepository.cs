namespace AcMECloud.Auth.Infrastructure.Repositories.Role
{
    /// <summary>
    /// The roles of admin_portal (user_role), through the existing system's role queries (QueryText.cs) and Dapper.
    /// Phase Admin 02 (Doc/Migration/Admin/02-Users-Roles-Rights).
    /// </summary>
    /// <param name="dapperHandler">Dapper on ConnectionStrings:ConnString (admin_portal).</param>
    public class RoleRepository(IDapperHandler dapperHandler): IRoleRepository
    {
        #region GET Methods

        /// <summary>
        /// Lists the portal roles.
        /// </summary>
        /// <remarks>
        /// Purpose: The legacy RoleView.aspx grid for a portal user.
        /// Repository Interaction: QueryText.UserRoleFetchAll (legacy UserRole.FetchAll, the ACCESSIBILITY block dropped as for a portal user): the
        /// roles with ACCESSIBILITY 0, so the Admin role (ACCESSIBILITY 1) is not listed, as in the legacy. user_role holds 3 rows; the query does
        /// not page.
        /// Response Details: The roles ordered by name; IsLocked is set by the service.
        /// </remarks>
        /// <returns>The roles.</returns>
        public async Task<List<RoleListResult>> GetRolesAsync()
        {
            var rows = await dapperHandler.QueryAsync<UserRoleRowResult>(QueryText.UserRoleFetchAll);
            return [.. rows.Select(row => new RoleListResult { RoleId = row.UserRoleId, RoleName = row.Name ?? string.Empty })];
        }

        /// <summary>
        /// Reads one role.
        /// </summary>
        /// <remarks>
        /// Purpose: The legacy RoleAdd.aspx for an existing role, and the checks before a rename or a delete.
        /// Repository Interaction: QueryText.UserRoleFetch (legacy UserRole.Fetch) with USERROLE_ID.
        /// Response Details: The role, or null; IsLocked is set by the service.
        /// </remarks>
        /// <param name="roleId">The identifier of the role.</param>
        /// <returns>The role, or null.</returns>
        public async Task<RoleListResult?> GetRoleByIdAsync(int roleId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserRoleId, roleId, DbType.Int32);
            var row = await dapperHandler.QueryFirstOrDefaultAsync<UserRoleRowResult>(QueryText.UserRoleFetch, parameters);
            return row is null ? null : new RoleListResult { RoleId = row.UserRoleId, RoleName = row.UserRole ?? string.Empty };
        }

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Adds a portal role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the legacy RoleAdd.aspx for a new role, as a portal user saves it.
        /// Repository Interaction: QueryText.UserRoleAdd (legacy UserRole.Add) with USERROLE (varchar 50) and ACCESSIBILITY 0 (DefaultNumber.Zero,
        /// legacy Accessibility.Both for a portal user).
        /// Response Details: The number of rows added.
        /// </remarks>
        /// <param name="roleName">The role name.</param>
        /// <returns>The number of rows added.</returns>
        public async Task<int> AddRoleAsync(string roleName)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Role.UserRole, roleName, DbType.String, size: SsoColumnLengths.UserRole);
            parameters.Add(Params.Common.Accessibility, (int)DefaultNumber.Zero, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.UserRoleAdd, parameters);
        }

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Renames a role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the legacy RoleAdd.aspx for an existing role.
        /// Repository Interaction: QueryText.UserRoleEdit (legacy UserRole.Edit) with USERROLE and USERROLE_ID.
        /// Response Details: The number of rows changed.
        /// </remarks>
        /// <param name="roleId">The identifier of the role.</param>
        /// <param name="roleName">The new name.</param>
        /// <returns>The number of rows changed.</returns>
        public async Task<int> UpdateRoleAsync(int roleId, string roleName)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Role.UserRole, roleName, DbType.String, size: SsoColumnLengths.UserRole);
            parameters.Add(Params.Common.UserRoleId, roleId, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.UserRoleEdit, parameters);
        }

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes a role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Delete button of the legacy RoleView.aspx.
        /// Repository Interaction: QueryText.UserRoleDelete (legacy UserRole.Delete) with USERROLE_ID. The foreign keys of user_info and rights_user
        /// refuse the delete while the role is used; the exception reaches the service, which answers it (legacy "Cannot Delete").
        /// Response Details: The number of rows deleted.
        /// </remarks>
        /// <param name="roleId">The identifier of the role.</param>
        /// <returns>The number of rows deleted.</returns>
        public async Task<int> DeleteRoleAsync(int roleId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserRoleId, roleId, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.UserRoleDelete, parameters);
        }

        #endregion DELETE Methods
    }
}
