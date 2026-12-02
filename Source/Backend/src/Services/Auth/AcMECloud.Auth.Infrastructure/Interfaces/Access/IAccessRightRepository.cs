namespace AcMECloud.Auth.Infrastructure.Interfaces.Access
{
    /// <summary>
    /// Reads, afresh for each request, what the server-side access check needs from admin_portal: the signed-in user's current role and status,
    /// and whether a role holds a right (phase Admin 02).
    /// </summary>
    public interface IAccessRightRepository
    {
        #region GET Methods

        /// <summary>
        /// Reads the signed-in user's current row.
        /// </summary>
        /// <param name="userId">The identifier of the signed-in user (UserContextData.UserId).</param>
        /// <returns>The user's identifier, role and status, or null when the user no longer exists.</returns>
        Task<CallerResult?> GetCallerAsync(int userId);

        /// <summary>
        /// Tells whether a role holds a right on the admin portal's menu (AcMECloud's menu tables, ADR-016).
        /// </summary>
        /// <param name="roleId">The role, read afresh from user_info.</param>
        /// <param name="moduleCode">The menu code (acme_menu.MENU_CODE), for example "User.Users".</param>
        /// <param name="activityCode">The right code (acme_menu_right.RIGHT_CODE), for example "Add".</param>
        /// <returns>True when acme_role_menu_right holds the right for the role.</returns>
        Task<bool> HasRoleRightAsync(int roleId, string moduleCode, string activityCode);

        #endregion GET Methods
    }
}
