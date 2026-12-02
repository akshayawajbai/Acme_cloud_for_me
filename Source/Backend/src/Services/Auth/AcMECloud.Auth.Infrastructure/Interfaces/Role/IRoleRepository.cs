namespace AcMECloud.Auth.Infrastructure.Interfaces.Role
{
    /// <summary>
    /// The roles of admin_portal (user_role), through the existing system's role queries (phase Admin 02).
    /// </summary>
    public interface IRoleRepository
    {
        #region GET Methods

        /// <summary>
        /// Lists the portal roles (legacy UserRole.FetchAll as a portal user runs it).
        /// </summary>
        /// <returns>The roles ordered by name.</returns>
        Task<List<RoleListResult>> GetRolesAsync();

        /// <summary>
        /// Reads one role.
        /// </summary>
        /// <param name="roleId">The identifier of the role.</param>
        /// <returns>The role, or null.</returns>
        Task<RoleListResult?> GetRoleByIdAsync(int roleId);

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Adds a portal role.
        /// </summary>
        /// <param name="roleName">The role name, trimmed.</param>
        /// <returns>The number of rows added.</returns>
        Task<int> AddRoleAsync(string roleName);

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Renames a role.
        /// </summary>
        /// <param name="roleId">The identifier of the role.</param>
        /// <param name="roleName">The new name, trimmed.</param>
        /// <returns>The number of rows changed.</returns>
        Task<int> UpdateRoleAsync(int roleId, string roleName);

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes a role.
        /// </summary>
        /// <param name="roleId">The identifier of the role.</param>
        /// <returns>The number of rows deleted.</returns>
        /// <exception cref="MySqlConnector.MySqlException">The database refuses it while user_info or rights_user rows use the role (foreign keys FK_user_info_role_id, FK_rights_user_user_role).</exception>
        Task<int> DeleteRoleAsync(int roleId);

        #endregion DELETE Methods
    }
}
