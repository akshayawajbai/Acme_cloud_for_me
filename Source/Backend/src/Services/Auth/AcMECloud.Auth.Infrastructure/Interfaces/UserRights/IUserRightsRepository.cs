namespace AcMECloud.Auth.Infrastructure.Interfaces.UserRights
{
    /// <summary>
    /// Data access of the rights per role of the admin portal: the roles (existing user_role) and AcMECloud's menu tables (ADR-016).
    /// </summary>
    public interface IUserRightsRepository
    {
        #region GET Methods

        /// <summary>
        /// Lists the roles whose rights can be set (the portal roles; the Admin role is not listed).
        /// </summary>
        /// <returns>The roles ordered by name.</returns>
        Task<List<RoleResult>> GetRightsRolesAsync();

        /// <summary>
        /// Reads the active menu entries of the admin portal and their active rights.
        /// </summary>
        /// <returns>The menu and its rights.</returns>
        Task<MenuRightsResult> GetMenuRightsAsync();

        /// <summary>
        /// Reads the rights a role has on the admin portal: its access level rows and the activities it is allowed.
        /// </summary>
        /// <param name="roleId">The role.</param>
        /// <returns>The access levels and the activity identifiers.</returns>
        Task<RoleRightsResult> GetRightsByRoleAsync(int roleId);

        #endregion GET Methods

        #region PUT Methods

        /// <summary>
        /// Replaces the access levels and the allowed activities of a role on the admin portal, in one transaction.
        /// </summary>
        /// <param name="input">The role, its access levels and its activities (already checked by the service).</param>
        /// <param name="createdBy">The signed-in user who saves.</param>
        /// <returns>The number of rows changed.</returns>
        Task<int> ReplaceRoleRightsAsync(RoleRightsDTO input, int createdBy);

        #endregion PUT Methods
    }
}
