namespace AcMECloud.Administration.Application.Contracts.Access
{
    /// <summary>
    /// The server-side access check of the Administration endpoints, on AcMECloud's dynamic menu (ADR-016), with the user and the role taken from the session (UserContextData).
    /// </summary>
    public interface IAccessRightService
    {
        /// <summary>
        /// Checks that the caller is signed in and that its session role holds a right.
        /// </summary>
        /// <param name="moduleCode">The menu code (acme_menu.MENU_CODE).</param>
        /// <param name="activityCode">The right code (acme_menu_right.RIGHT_CODE).</param>
        /// <returns>200 with the session user (UserDetails) in ResultData; 401; 403.</returns>
        Task<ResultArgs> CheckRightAsync(string moduleCode, string activityCode);
    }
}
