namespace AcMECloud.Auth.Application.Contracts.Access
{
    /// <summary>
    /// The server-side access check of the user management endpoints (phase Admin 02): the caller must be signed in and active, and, for a
    /// guarded action, its role must hold the action's menu right (AcMECloud's menu tables, ADR-016), read afresh from admin_portal on every
    /// request. The services call it inside their
    /// own try/catch.
    /// </summary>
    public interface IAccessRightService
    {
        #region GET Methods

        /// <summary>
        /// Checks that the caller is signed in, still exists and is active.
        /// </summary>
        /// <returns>Success with the caller (CallerResult) in ResultData, or UnAuthorized.</returns>
        Task<ResultArgs> CheckSignedInAsync();

        /// <summary>
        /// Checks that the caller is signed in and active and that its role holds a right (the Admin role holds every right).
        /// </summary>
        /// <param name="moduleCode">The menu code (acme_menu.MENU_CODE; RightsCodes), for example "User.Users".</param>
        /// <param name="activityCode">The right code (acme_menu_right.RIGHT_CODE; RightsCodes), for example "Add".</param>
        /// <returns>Success with the caller (CallerResult) in ResultData, UnAuthorized or Forbidden.</returns>
        Task<ResultArgs> CheckRightAsync(string moduleCode, string activityCode);

        #endregion GET Methods
    }
}
