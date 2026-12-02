namespace AcMECloud.Auth.Application.Services.UserRights
{
    /// <summary>
    /// The rights per role of the admin portal on AcMECloud's dynamic menu (ADR-016: acme_menu, acme_menu_right, acme_role_menu_right in
    /// admin_portal), phase Admin 02 reworked by the owner's decision of 2026-11-27. Reading checks the right User.UserRights/View on the server,
    /// saving User.UserRights/Save. A right saved for a role takes effect for its users' menu at their next sign-in (the session carries the menu
    /// and the rights); the API checks read the database on every call, so they act at once.
    /// </summary>
    /// <param name="repository">The roles and the menu tables of admin_portal.</param>
    /// <param name="accessRight">The server-side access check.</param>
    /// <param name="userContext">The signed-in user (the saver and the logs).</param>
    /// <param name="logger">The logger.</param>
    public class UserRightsService(IUserRightsRepository repository, IAccessRightService accessRight, UserContextData userContext, ILogger<UserRightsService> logger): IUserRightsService
    {
        #region GET Methods

        /// <summary>
        /// Lists the roles whose rights can be set.
        /// </summary>
        /// <remarks>
        /// Purpose: The role list of the User Rights page.
        /// Request Flow: UserRightsController.GetRightsRoles() -> UserRightsService.GetRightsRolesAsync() -> IAccessRightService, IUserRightsRepository.
        /// Validation Details: None (no input).
        /// Business Logic: Right User.UserRights/View. The portal roles (ACCESSIBILITY 0): the Admin role, which holds every right, is not listed.
        /// Repository Interaction: IUserRightsRepository.GetRightsRolesAsync().
        /// Response Details: 200 with the list; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <returns>The ResultArgs with the roles.</returns>
        public async Task<ResultArgs> GetRightsRolesAsync()
        {
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UserRightsMenu, RightsCodes.View);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = await repository.GetRightsRolesAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(GetRightsRolesAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Reads the admin portal's menu and its rights.
        /// </summary>
        /// <remarks>
        /// Purpose: The tree of the User Rights page: each menu entry with the rights a role can be given on it.
        /// Request Flow: UserRightsController.GetMenuRights() -> UserRightsService.GetMenuRightsAsync() -> IAccessRightService, IUserRightsRepository.
        /// Validation Details: None (no input).
        /// Business Logic: Right User.UserRights/View. Active entries and rights only.
        /// Repository Interaction: IUserRightsRepository.GetMenuRightsAsync().
        /// Response Details: 200 with { menus, rights }; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <returns>The ResultArgs with the menu and its rights.</returns>
        public async Task<ResultArgs> GetMenuRightsAsync()
        {
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UserRightsMenu, RightsCodes.View);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = await repository.GetMenuRightsAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(GetMenuRightsAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Reads the rights a role has: its access level on each module and page, and its allowed activities.
        /// </summary>
        /// <remarks>
        /// Purpose: The choices of the User Rights page for the selected role.
        /// Request Flow: UserRightsController.GetRightsByRole() -> UserRightsService.GetRightsByRoleAsync() -> IAccessRightService, IUserRightsRepository.
        /// Validation Details: RoleIdDTOValidator before the action.
        /// Business Logic: Right User.UserRights/View. The role must be one of GetRightsRoles (a portal role other than Admin), else 422.
        /// Repository Interaction: IUserRightsRepository.GetRightsRolesAsync(), GetRightsByRoleAsync().
        /// Response Details: 200 with { menus: [{ menuId, accessLevel }], menuRightIds } (a menu left out is Deny); 401; 403; 422; 500 on an
        /// exception (logged).
        /// </remarks>
        /// <param name="input">The role.</param>
        /// <returns>The ResultArgs with the role's access levels and activities.</returns>
        public async Task<ResultArgs> GetRightsByRoleAsync(RoleIdDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UserRightsMenu, RightsCodes.View);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                var roles = await repository.GetRightsRolesAsync();
                if (!roles.Any(role => role.RoleId == input.RoleId))
                {
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = AuthMessages.RoleIdInvalid;
                    return result;
                }

                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = await repository.GetRightsByRoleAsync(input.RoleId);
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(GetRightsByRoleAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion GET Methods

        #region PUT Methods

        /// <summary>
        /// Replaces the access levels and the allowed activities of a role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save of the User Rights page (Module > Sub Module > Activity, ADR-016).
        /// Request Flow: UserRightsController.SaveRightsByRole() -> UserRightsService.SaveRightsByRoleAsync() -> IAccessRightService, IUserRightsRepository.
        /// Validation Details: RoleRightsDTOValidator before the action (role positive; menu identifiers positive and distinct, access levels 0 to 2;
        /// activity identifiers positive and distinct; each list at most UserRightsLimits.MaxRightsPerSave).
        /// Business Logic: Right User.UserRights/Save. 422 when: the role is not one of GetRightsRoles (RoleIdInvalid); a menu is not an active menu
        /// entry of the admin portal (MenuInvalid); a module (a top-level entry without a route) is Read Only (AccessLevelInvalid); an activity is not
        /// an active activity (MenuRightInvalid); an activity's page is not at Read/Write by the submitted levels: its own level, or Deny when its
        /// module is Deny (ActivityNeedsReadWrite). The lists replace the role's rights (a menu left out is Deny, an activity left out is not
        /// allowed), in one transaction, saved by the signed-in user (UserContextData.UserId).
        /// Repository Interaction: IUserRightsRepository.GetRightsRolesAsync(), GetMenuRightsAsync(), ReplaceRoleRightsAsync().
        /// Response Details: 200 UserManagementMessages.RightsSaved; 401; 403; 422; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The role, its access levels and its allowed activities.</param>
        /// <returns>The ResultArgs with the API message.</returns>
        public async Task<ResultArgs> SaveRightsByRoleAsync(RoleRightsDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UserRightsMenu, RightsCodes.Save);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                var roles = await repository.GetRightsRolesAsync();
                if (!roles.Any(role => role.RoleId == input.RoleId))
                {
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = AuthMessages.RoleIdInvalid;
                    return result;
                }

                var menu = await repository.GetMenuRightsAsync();
                var menus = menu.Menus.ToDictionary(item => item.MenuId);
                var rights = menu.Rights.ToDictionary(item => item.MenuRightId);
                var levels = input.Menus.ToDictionary(item => item.MenuId, item => item.AccessLevel);
                string? refusal = null;
                if (input.Menus.Any(item => !menus.ContainsKey(item.MenuId)))
                {
                    refusal = UserManagementMessages.MenuInvalid;
                }
                else if (input.Menus.Any(item => item.AccessLevel == AcmeMenuCodes.AccessReadOnly && menus[item.MenuId].ParentMenuId is null && string.IsNullOrWhiteSpace(menus[item.MenuId].RoutePath)))
                {
                    refusal = UserManagementMessages.AccessLevelInvalid;
                }
                else if (input.MenuRightIds.Any(id => !rights.ContainsKey(id)))
                {
                    refusal = UserManagementMessages.MenuRightInvalid;
                }
                else if (input.MenuRightIds.Select(id => menus[rights[id].MenuId]).Any(page => levels.GetValueOrDefault(page.MenuId) != AcmeMenuCodes.AccessReadWrite || (page.ParentMenuId is int moduleId && levels.GetValueOrDefault(moduleId) == AcmeMenuCodes.AccessDeny)))
                {
                    refusal = UserManagementMessages.ActivityNeedsReadWrite;
                }

                if (refusal is not null)
                {
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = refusal;
                    return result;
                }

                int changed = await repository.ReplaceRoleRightsAsync(input, userContext.UserId);
                AppLogger.LogInformation(logger, null, UserManagementLogMessages.RightsSaved, input.RoleId, userContext.UserId, input.MenuRightIds.Count, changed);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = UserManagementMessages.RightsSaved;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(SaveRightsByRoleAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion PUT Methods
    }
}
