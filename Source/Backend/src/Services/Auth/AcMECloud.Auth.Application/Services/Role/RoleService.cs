namespace AcMECloud.Auth.Application.Services.Role
{
    /// <summary>
    /// The role management of the admin portal, phase Admin 02 (Doc/Migration/Admin/02-Users-Roles-Rights): the legacy RoleView.aspx and
    /// RoleAdd.aspx on the existing admin_portal roles, for a portal user. Every method first checks its own right of the User Role page (User.UserRoles, ADR-016) on the server
    /// (the legacy pages had no check). The roles named "Admin" and "Branch Admin", and the Admin role itself, are locked as in the legacy.
    /// </summary>
    /// <param name="repository">The roles of admin_portal.</param>
    /// <param name="accessRight">The server-side access check.</param>
    /// <param name="userContext">The signed-in user (logs).</param>
    /// <param name="logger">The logger.</param>
    public class RoleService(IRoleRepository repository, IAccessRightService accessRight, UserContextData userContext, ILogger<RoleService> logger): IRoleService
    {
        #region GET Methods

        /// <summary>
        /// Lists the portal roles.
        /// </summary>
        /// <remarks>
        /// Purpose: The grid of the legacy RoleView.aspx.
        /// Request Flow: RoleController.GetRoles() -> RoleService.GetRolesAsync() -> IAccessRightService, IRoleRepository.GetRolesAsync().
        /// Validation Details: None (no input).
        /// Business Logic: Right User.UserRoles/View. IsLocked is true for the names in RoleLimits.LockedRoleNames and for the Admin role (the legacy
        /// disables Edit and Delete for them).
        /// Repository Interaction: IRoleRepository.GetRolesAsync().
        /// Response Details: 200 with the list; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <returns>The ResultArgs with the roles.</returns>
        public async Task<ResultArgs> GetRolesAsync()
        {
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UserRolesMenu, RightsCodes.View);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                var roles = await repository.GetRolesAsync();
                roles.ForEach(role => role.IsLocked = role.RoleId == AuthenticationLimits.AdminRoleId || RoleLimits.LockedRoleNames.Contains(role.RoleName, StringComparer.Ordinal));
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = roles;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(GetRolesAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Reads one role.
        /// </summary>
        /// <remarks>
        /// Purpose: The legacy RoleAdd.aspx for an existing role.
        /// Request Flow: RoleController.GetRoleById() -> RoleService.GetRoleByIdAsync() -> IAccessRightService, IRoleRepository.GetRoleByIdAsync().
        /// Validation Details: RoleIdDTOValidator (a positive identifier).
        /// Business Logic: Right User.UserRoles/View; IsLocked as in GetRolesAsync.
        /// Repository Interaction: IRoleRepository.GetRoleByIdAsync().
        /// Response Details: 200 with RoleListResult; 404 RoleNotFound; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The role identifier.</param>
        /// <returns>The ResultArgs with the role.</returns>
        public async Task<ResultArgs> GetRoleByIdAsync(RoleIdDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UserRolesMenu, RightsCodes.View);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                var role = await repository.GetRoleByIdAsync(input.RoleId);
                if (role is null)
                {
                    result.StatusCode = ErrorCodes.NotFound;
                    result.StatusMessage = UserManagementMessages.RoleNotFound;
                    return result;
                }

                role.IsLocked = role.RoleId == AuthenticationLimits.AdminRoleId || RoleLimits.LockedRoleNames.Contains(role.RoleName, StringComparer.Ordinal);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = role;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(GetRoleByIdAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Adds a portal role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the legacy RoleAdd.aspx for a new role.
        /// Request Flow: RoleController.SaveRole() -> RoleService.SaveRoleAsync() -> IAccessRightService, IRoleRepository.
        /// Validation Details: RoleDTOValidator (present, at most 30 characters).
        /// Business Logic: Right User.UserRoles/Add. The name is trimmed, as the legacy does. A name already in the role list (compared without case,
        /// as the column collation does) is refused before the insert; a name only the unique key Index_Unique_UserRole knows (the Admin role is
        /// not in the portal list) is refused by the database and answered the same way.
        /// Repository Interaction: IRoleRepository.GetRolesAsync(), AddRoleAsync().
        /// Response Details: 201 RoleSaved; 409 RoleNameExists; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The role name.</param>
        /// <returns>The ResultArgs of the save.</returns>
        public async Task<ResultArgs> SaveRoleAsync(RoleDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UserRolesMenu, RightsCodes.Add);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                string roleName = input.RoleName.Trim();
                var roles = await repository.GetRolesAsync();
                if (roles.Any(role => string.Equals(role.RoleName, roleName, StringComparison.OrdinalIgnoreCase)))
                {
                    result.StatusCode = ErrorCodes.Conflict;
                    result.StatusMessage = UserManagementMessages.RoleNameExists;
                    return result;
                }

                await repository.AddRoleAsync(roleName);
                AppLogger.LogInformation(logger, null, UserManagementLogMessages.RoleAdded, userContext.UserId);
                result.StatusCode = ErrorCodes.Created;
                result.StatusMessage = UserManagementMessages.RoleSaved;
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                result.StatusCode = ErrorCodes.Conflict;
                result.StatusMessage = UserManagementMessages.RoleNameExists;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(SaveRoleAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Renames a role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the legacy RoleAdd.aspx for an existing role.
        /// Request Flow: RoleController.UpdateRole() -> RoleService.UpdateRoleAsync() -> IAccessRightService, IRoleRepository.
        /// Validation Details: RoleUpdateDTOValidator (a positive identifier, the name present and at most 30 characters).
        /// Business Logic: Right User.UserRoles/Edit. The role must exist; a locked role (Admin, Branch Admin) is refused, as the legacy disables its
        /// Edit link. The new name must not be another role's (checked first, and by the unique key).
        /// Repository Interaction: IRoleRepository.GetRoleByIdAsync(), GetRolesAsync(), UpdateRoleAsync().
        /// Response Details: 200 RoleSaved; 404 RoleNotFound; 422 RoleLocked; 409 RoleNameExists; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The role and its new name.</param>
        /// <returns>The ResultArgs of the rename.</returns>
        public async Task<ResultArgs> UpdateRoleAsync(RoleUpdateDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UserRolesMenu, RightsCodes.Edit);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                string roleName = input.RoleName.Trim();
                var role = await repository.GetRoleByIdAsync(input.RoleId);
                if (role is null || role.RoleId == AuthenticationLimits.AdminRoleId || RoleLimits.LockedRoleNames.Contains(role.RoleName, StringComparer.Ordinal))
                {
                    result.StatusCode = role is null ? ErrorCodes.NotFound : ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = role is null ? UserManagementMessages.RoleNotFound : UserManagementMessages.RoleLocked;
                    return result;
                }

                var roles = await repository.GetRolesAsync();
                if (roles.Any(other => other.RoleId != input.RoleId && string.Equals(other.RoleName, roleName, StringComparison.OrdinalIgnoreCase)))
                {
                    result.StatusCode = ErrorCodes.Conflict;
                    result.StatusMessage = UserManagementMessages.RoleNameExists;
                    return result;
                }

                await repository.UpdateRoleAsync(input.RoleId, roleName);
                AppLogger.LogInformation(logger, null, UserManagementLogMessages.RoleUpdated, input.RoleId, userContext.UserId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = UserManagementMessages.RoleSaved;
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                result.StatusCode = ErrorCodes.Conflict;
                result.StatusMessage = UserManagementMessages.RoleNameExists;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(UpdateRoleAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes a role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Delete button of the legacy RoleView.aspx.
        /// Request Flow: RoleController.DeleteRole() -> RoleService.DeleteRoleAsync() -> IAccessRightService, IRoleRepository.
        /// Validation Details: RoleIdDTOValidator (a positive identifier).
        /// Business Logic: Right User.UserRoles/Delete. The role must exist; a locked role is refused. As the legacy, the database decides whether the
        /// role is still used: the foreign keys of user_info and rights_user refuse the delete (MySQL error 1451), which is answered RoleInUse
        /// (the legacy showed "Cannot Delete").
        /// Repository Interaction: IRoleRepository.GetRoleByIdAsync(), DeleteRoleAsync().
        /// Response Details: 200 RoleDeleted; 404 RoleNotFound; 422 RoleLocked; 409 RoleInUse; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The role identifier.</param>
        /// <returns>The ResultArgs of the delete.</returns>
        public async Task<ResultArgs> DeleteRoleAsync(RoleIdDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UserRolesMenu, RightsCodes.Delete);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                var role = await repository.GetRoleByIdAsync(input.RoleId);
                if (role is null || role.RoleId == AuthenticationLimits.AdminRoleId || RoleLimits.LockedRoleNames.Contains(role.RoleName, StringComparer.Ordinal))
                {
                    result.StatusCode = role is null ? ErrorCodes.NotFound : ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = role is null ? UserManagementMessages.RoleNotFound : UserManagementMessages.RoleLocked;
                    return result;
                }

                await repository.DeleteRoleAsync(input.RoleId);
                AppLogger.LogInformation(logger, null, UserManagementLogMessages.RoleDeleted, input.RoleId, userContext.UserId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = UserManagementMessages.RoleDeleted;
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.RowIsReferenced2)
            {
                AppLogger.LogWarning(logger, null, UserManagementLogMessages.RoleInUse, input.RoleId);
                result.StatusCode = ErrorCodes.Conflict;
                result.StatusMessage = UserManagementMessages.RoleInUse;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(DeleteRoleAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion DELETE Methods
    }
}
