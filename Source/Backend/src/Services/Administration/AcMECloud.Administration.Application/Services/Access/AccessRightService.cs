namespace AcMECloud.Administration.Application.Services.Access
{
    /// <summary>
    /// The server-side access check of the Administration endpoints (phase Admin 07, Reply Ticket), on AcMECloud's dynamic menu (ADR-016): the
    /// user and the role are the session values of the signed-in user (UserContextData, from the validated token; the owner's decision of
    /// 2026-11-27), the Admin role (USERROLE_ID 1) holds every right, and any other role needs the right of the page, read from the menu tables.
    /// </summary>
    /// <param name="repository">The access data of admin_portal.</param>
    /// <param name="userContext">The signed-in user of the request (the session values).</param>
    /// <param name="logger">The logger.</param>
    public class AccessRightService(IAccessRightRepository repository, UserContextData userContext, ILogger<AccessRightService> logger): IAccessRightService
    {
        #region GET Methods

        /// <summary>
        /// Checks that the caller is signed in and that its session role holds a right.
        /// </summary>
        /// <remarks>
        /// Purpose: The first step of every Administration endpoint.
        /// Request Flow: TicketService -> AccessRightService.CheckRightAsync() -> IAccessRightRepository.HasRoleRightAsync().
        /// Business Logic: No token or no session user (UserId 0) answers 401 without a database call. A token of another portal than Admin (a
        /// head-office session, whose role ids are those of its own database) answers 403 before the role is looked at (ADR-021: a head-office
        /// role 1 is never the admin portal's Admin). The session role Admin passes; any other
        /// role passes only when it holds the right on an active menu entry. The user is not read again from user_info: the session values of the
        /// token are used. Exceptions are not caught here: the calling service's try/catch answers them.
        /// Repository Interaction: IAccessRightRepository.HasRoleRightAsync().
        /// Response Details: 200 with the session user (UserDetails) in ResultData; 401 UnAuthorized; 403 Forbidden.
        /// </remarks>
        /// <param name="moduleCode">The menu code (acme_menu.MENU_CODE).</param>
        /// <param name="activityCode">The right code (acme_menu_right.RIGHT_CODE).</param>
        /// <returns>The outcome of the check.</returns>
        public async Task<ResultArgs> CheckRightAsync(string moduleCode, string activityCode)
        {
            ArgumentNullException.ThrowIfNull(moduleCode);
            ArgumentNullException.ThrowIfNull(activityCode);
            var result = new ResultArgs();
            var caller = userContext.UserId > 0 ? userContext.UserDetails.FirstOrDefault() : null;
            if (caller is null)
            {
                AppLogger.LogWarning(logger, null, AdministrationLogMessages.CallerRefused, userContext.UserId);
                result.StatusCode = ErrorCodes.UnAuthorized;
                result.StatusMessage = ErrorMessages.UnAuthorized;
                return result;
            }

            if (!string.Equals(userContext.Portal, Constant.PortalName.Admin, StringComparison.Ordinal))
            {
                AppLogger.LogWarning(logger, null, AdministrationLogMessages.PortalRefused, userContext.UserId, userContext.Portal);
                result.StatusCode = ErrorCodes.Forbidden;
                result.StatusMessage = ErrorMessages.Forbidden;
                return result;
            }

            if (userContext.RoleId != TicketLimits.AdminRoleId && !await repository.HasRoleRightAsync(userContext.RoleId, moduleCode, activityCode))
            {
                AppLogger.LogWarning(logger, null, AdministrationLogMessages.AccessRefused, userContext.UserId, userContext.RoleId, moduleCode, activityCode);
                result.StatusCode = ErrorCodes.Forbidden;
                result.StatusMessage = ErrorMessages.Forbidden;
                return result;
            }

            result.StatusCode = ErrorCodes.Success;
            result.StatusMessage = ErrorMessages.Success;
            result.ResultData = caller;
            return result;
        }

        #endregion GET Methods
    }
}
