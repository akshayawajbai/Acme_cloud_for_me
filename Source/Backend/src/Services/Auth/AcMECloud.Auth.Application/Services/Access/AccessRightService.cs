namespace AcMECloud.Auth.Application.Services.Access
{
    /// <summary>
    /// The server-side access check of the user management endpoints (phase Admin 02), on AcMECloud's dynamic menu (ADR-016):
    /// the Admin role (USERROLE_ID 1) holds every right, as in the legacy; any other role needs an acme_role_menu_right row for the menu code and
    /// right code. The user and the role are read afresh from user_info, never trusted from the token, and an inactive user is refused.
    /// </summary>
    /// <param name="repository">The access data of admin_portal.</param>
    /// <param name="userContext">The signed-in user of the request.</param>
    /// <param name="logger">The logger.</param>
    public class AccessRightService(IAccessRightRepository repository, UserContextData userContext, ILogger<AccessRightService> logger): IAccessRightService
    {
        #region GET Methods

        /// <summary>
        /// Checks that the caller is signed in, still exists and is active.
        /// </summary>
        /// <remarks>
        /// Purpose: The first step of every user management endpoint, and the whole check of My Profile.
        /// Request Flow: {Feature}Service -> AccessRightService.CheckSignedInAsync() -> IAccessRightRepository.GetCallerAsync().
        /// Business Logic: A token of another portal than Admin answers Forbidden before any database call (ADR-021: the user and role ids of a
        /// head-office session are those of its own database and must never be looked up in admin_portal). No token (UserId 0) answers UnAuthorized without a database call; a user that no longer exists or whose STATUS is not 1
        /// (deactivated after the token was issued) answers UnAuthorized (rule 0.9). Exceptions are not caught here: the calling service's
        /// try/catch answers them.
        /// Repository Interaction: IAccessRightRepository.GetCallerAsync().
        /// Response Details: 200 with the caller (CallerResult) in ResultData; 401 UnAuthorized.
        /// </remarks>
        /// <returns>The outcome of the check.</returns>
        public async Task<ResultArgs> CheckSignedInAsync()
        {
            var result = new ResultArgs();
            if (userContext.UserId > 0 && !string.Equals(userContext.Portal, SsoPortals.Admin, StringComparison.Ordinal))
            {
                AppLogger.LogWarning(logger, null, UserManagementLogMessages.PortalRefused, userContext.UserId, userContext.Portal);
                result.StatusCode = ErrorCodes.Forbidden;
                result.StatusMessage = ErrorMessages.Forbidden;
                return result;
            }

            var caller = userContext.UserId > 0 ? await repository.GetCallerAsync(userContext.UserId) : null;
            if (caller is null || caller.Status != (int)DefaultNumber.One)
            {
                AppLogger.LogWarning(logger, null, UserManagementLogMessages.CallerRefused, userContext.UserId);
                result.StatusCode = ErrorCodes.UnAuthorized;
                result.StatusMessage = ErrorMessages.UnAuthorized;
                return result;
            }

            result.StatusCode = ErrorCodes.Success;
            result.StatusMessage = ErrorMessages.Success;
            result.ResultData = caller;
            return result;
        }

        /// <summary>
        /// Checks that the caller is signed in and active and that its role holds a right.
        /// </summary>
        /// <remarks>
        /// Purpose: The server-side right check of the User, User Role and User Rights endpoints (each action names its menu right, for
        /// example User.Users/Add; UserManagementLimits.RightsCodes).
        /// Request Flow: {Feature}Service -> AccessRightService.CheckRightAsync() -> CheckSignedInAsync(), IAccessRightRepository.HasRoleRightAsync().
        /// Business Logic: After CheckSignedInAsync, the role read afresh from user_info is used: the Admin role (AuthenticationLimits.AdminRoleId)
        /// passes, as in the legacy; any other role passes only when it holds the right on an active menu entry (acme_role_menu_right), granted on
        /// the User Rights page.
        /// Repository Interaction: IAccessRightRepository.GetCallerAsync(), HasRoleRightAsync().
        /// Response Details: 200 with the caller in ResultData; 401 UnAuthorized; 403 Forbidden (ErrorMessages.Forbidden).
        /// </remarks>
        /// <param name="moduleCode">The menu code (acme_menu.MENU_CODE), for example "User.Users".</param>
        /// <param name="activityCode">The right code (acme_menu_right.RIGHT_CODE), for example "Add".</param>
        /// <returns>The outcome of the check.</returns>
        public async Task<ResultArgs> CheckRightAsync(string moduleCode, string activityCode)
        {
            ArgumentNullException.ThrowIfNull(moduleCode);
            ArgumentNullException.ThrowIfNull(activityCode);
            var result = await CheckSignedInAsync();
            if (result.ResultData is not CallerResult caller || caller.RoleId == AuthenticationLimits.AdminRoleId || await repository.HasRoleRightAsync(caller.RoleId, moduleCode, activityCode))
            {
                return result;
            }

            AppLogger.LogWarning(logger, null, UserManagementLogMessages.AccessRefused, caller.UserId, caller.RoleId, moduleCode, activityCode);
            result.StatusCode = ErrorCodes.Forbidden;
            result.StatusMessage = ErrorMessages.Forbidden;
            result.ResultData = null;
            return result;
        }

        #endregion GET Methods
    }
}
