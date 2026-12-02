namespace AcMECloud.Administration.Infrastructure.Interfaces.Access
{
    /// <summary>
    /// The data of the server-side access check of the Administration service, on admin_portal: the right of a role from
    /// AcMECloud's menu tables (ADR-016); the user and the role come from the session (UserContextData).
    /// </summary>
    public interface IAccessRightRepository
    {
        /// <summary>
        /// Tells whether a role holds a right on the admin portal's menu.
        /// </summary>
        /// <param name="roleId">The role.</param>
        /// <param name="moduleCode">The menu code (acme_menu.MENU_CODE), for example "Ticketing.ReplyTicket".</param>
        /// <param name="activityCode">The right code (acme_menu_right.RIGHT_CODE), for example "Reply".</param>
        /// <returns>True when the role holds the right.</returns>
        Task<bool> HasRoleRightAsync(int roleId, string moduleCode, string activityCode);
    }
}
