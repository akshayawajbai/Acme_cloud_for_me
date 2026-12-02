namespace AcMECloud.Auth.Application.Services.User
{
    /// <summary>
    /// The portal user management of the admin portal, phase Admin 02 (Doc/Migration/Admin/02-Users-Roles-Rights): the legacy UserView.aspx and
    /// UserAdd.aspx on the existing admin_portal users, for a portal user (legacy DataBaseType.Portal). Every method first checks
    /// its own right of the User page (User.Users, ADR-016) on the server (IAccessRightService). Passwords are encrypted with the existing
    /// system's scheme (ILegacyPasswordCipher) and
    /// never returned or logged; the reset mail carries the new password, as the owner decided.
    /// </summary>
    /// <param name="repository">The portal users of admin_portal.</param>
    /// <param name="accessRight">The server-side access check.</param>
    /// <param name="passwordCipher">The existing system's password encryption.</param>
    /// <param name="mailService">The SMTP mail service (password reset mail).</param>
    /// <param name="userContext">The signed-in user (logs).</param>
    /// <param name="logger">The logger.</param>
    public class UserService(IUserRepository repository, IAccessRightService accessRight, ILegacyPasswordCipher passwordCipher, ISmtpMailService mailService, UserContextData userContext, ILogger<UserService> logger): IUserService
    {
        #region GET Methods

        /// <summary>
        /// Lists the portal users the signed-in user created.
        /// </summary>
        /// <remarks>
        /// Purpose: The grid of the legacy UserView.aspx.
        /// Request Flow: UserController.GetUsers() -> UserService.GetUsersAsync() -> IAccessRightService, IUserRepository.GetUsersAsync().
        /// Validation Details: None (no input).
        /// Business Logic: Right User.Users/View. As the legacy, only the users whose CREATEDBY is the signed-in user are listed. The whole list is
        /// returned: the legacy query does not page and the phase document has not allowed paging in the repository (reported).
        /// Repository Interaction: IUserRepository.GetUsersAsync().
        /// Response Details: 200 with the list (may be empty); 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <returns>The ResultArgs with the list of UserListResult.</returns>
        public async Task<ResultArgs> GetUsersAsync()
        {
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.View);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = await repository.GetUsersAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(GetUsersAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Reads one portal user, without the password.
        /// </summary>
        /// <remarks>
        /// Purpose: The legacy UserAdd.aspx for an existing user (the form is filled; the legacy also filled the password boxes with the decrypted
        /// password, which is not done: the edit form never receives the password).
        /// Request Flow: UserController.GetUserById() -> UserService.GetUserByIdAsync() -> IAccessRightService, IUserRepository.GetUserByIdAsync().
        /// Validation Details: UserIdDTOValidator (a positive identifier).
        /// Business Logic: Right User.Users/View.
        /// Repository Interaction: IUserRepository.GetUserByIdAsync().
        /// Response Details: 200 with UserDetailResult; 404 UserNotFound; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The user identifier.</param>
        /// <returns>The ResultArgs with the user.</returns>
        public async Task<ResultArgs> GetUserByIdAsync(UserIdDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.View);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                var user = await repository.GetUserByIdAsync(input.UserId);
                result.StatusCode = user is null ? ErrorCodes.NotFound : ErrorCodes.Success;
                result.StatusMessage = user is null ? UserManagementMessages.UserNotFound : ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = user;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(GetUserByIdAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Tells whether a user name is already used.
        /// </summary>
        /// <remarks>
        /// Purpose: The user name box of the legacy UserAdd.aspx (txtUserName_TextChanged), which warned when the name was taken.
        /// Request Flow: UserController.CheckUserName() -> UserService.CheckUserNameAsync() -> IAccessRightService, IUserRepository.UserNameExistsAsync().
        /// Validation Details: AccountUserNameDTOValidator (present, at most 50 characters).
        /// Business Logic: Right User.Users/View. The name is trimmed, as the legacy does.
        /// Repository Interaction: IUserRepository.UserNameExistsAsync().
        /// Response Details: 200 UserNameAvailable; 409 UserNameExists; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The user name.</param>
        /// <returns>The ResultArgs of the check.</returns>
        public async Task<ResultArgs> CheckUserNameAsync(AccountUserNameDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.View);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                bool exists = await repository.UserNameExistsAsync(input.UserName.Trim());
                result.StatusCode = exists ? ErrorCodes.Conflict : ErrorCodes.Success;
                result.StatusMessage = exists ? UserManagementMessages.UserNameExists : UserManagementMessages.UserNameAvailable;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(CheckUserNameAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Lists the roles the user form offers to the signed-in user.
        /// </summary>
        /// <remarks>
        /// Purpose: The Role box of the legacy UserAdd.aspx (BindRole).
        /// Request Flow: UserController.GetRoleOptions() -> UserService.GetRoleOptionsAsync() -> IAccessRightService, IUserRepository.GetRoleOptionsAsync().
        /// Validation Details: None (no input).
        /// Business Logic: Right User.Users/View. As the legacy, the portal roles (ACCESSIBILITY 0) except the caller's own role, read afresh.
        /// Repository Interaction: IUserRepository.GetRoleOptionsAsync().
        /// Response Details: 200 with the list of RoleResult; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <returns>The ResultArgs with the roles.</returns>
        public async Task<ResultArgs> GetRoleOptionsAsync()
        {
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.View);
                if (access.StatusCode != ErrorCodes.Success || access.ResultData is not CallerResult caller)
                {
                    return access;
                }

                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = await repository.GetRoleOptionsAsync(caller.RoleId);
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(GetRoleOptionsAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Adds a portal user.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the legacy UserAdd.aspx for a new user.
        /// Request Flow: UserController.SaveUser() -> UserService.SaveUserAsync() -> IAccessRightService, IUserRepository.
        /// Validation Details: UserAddDTOValidator (the legacy form rules).
        /// Business Logic: Right User.Users/Add. As the legacy, every text is trimmed (the password too) and the e-mail is lower-cased. The role must
        /// be one of the role options of the caller (the legacy offered only those). The user name must be free (checked here and by the unique
        /// key UNI_USERNAME; the legacy did not check). The password is encrypted once with the existing system's scheme. The user is added
        /// active, with CREATEDBY = the signed-in user, USER_TYPE 0 and PASSWORD_STATUS left at its default 0 (must change at first sign-in).
        /// Repository Interaction: IUserRepository.GetRoleOptionsAsync(), UserNameExistsAsync(), AddUserAsync().
        /// Response Details: 201 UserSaved; 422 AuthMessages.RoleIdInvalid; 409 UserNameExists; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The user form with the password.</param>
        /// <returns>The ResultArgs of the save.</returns>
        public async Task<ResultArgs> SaveUserAsync(UserAddDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.Add);
                if (access.StatusCode != ErrorCodes.Success || access.ResultData is not CallerResult caller)
                {
                    return access;
                }

                ObjectStringTrimmer.TrimAllStrings(input);
                input.EmailId = input.EmailId.ToLowerInvariant();
                var roles = await repository.GetRoleOptionsAsync(caller.RoleId);
                if (!roles.Any(role => role.RoleId == input.RoleId))
                {
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = AuthMessages.RoleIdInvalid;
                    return result;
                }

                if (await repository.UserNameExistsAsync(input.UserName))
                {
                    result.StatusCode = ErrorCodes.Conflict;
                    result.StatusMessage = UserManagementMessages.UserNameExists;
                    return result;
                }

                await repository.AddUserAsync(input, passwordCipher.Encrypt(input.Password));
                AppLogger.LogInformation(logger, null, UserManagementLogMessages.UserAdded, input.RoleId, caller.UserId);
                result.StatusCode = ErrorCodes.Created;
                result.StatusMessage = UserManagementMessages.UserSaved;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(SaveUserAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Updates a portal user, without the password.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the legacy UserAdd.aspx for an existing user.
        /// Request Flow: UserController.UpdateUser() -> UserService.UpdateUserAsync() -> IAccessRightService, IUserRepository.
        /// Validation Details: UserUpdateDTOValidator (the legacy form rules without user name and password).
        /// Business Logic: Right User.Users/Edit. Texts are trimmed and the e-mail lower-cased, as the legacy does. The user must exist. The role of
        /// the Admin user (USER_ID 1) is never changed (the legacy disables its Role box): its stored role is written whatever the request says;
        /// for any other user the role must be one of the caller's role options. The user name is written back unchanged and CREATEDBY becomes
        /// the signed-in user, as the legacy query does.
        /// Repository Interaction: IUserRepository.GetUserByIdAsync(), GetRoleOptionsAsync(), UpdateUserAsync().
        /// Response Details: 200 UserSaved; 404 UserNotFound; 422 AuthMessages.RoleIdInvalid; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The user form.</param>
        /// <returns>The ResultArgs of the update.</returns>
        public async Task<ResultArgs> UpdateUserAsync(UserUpdateDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.Edit);
                if (access.StatusCode != ErrorCodes.Success || access.ResultData is not CallerResult caller)
                {
                    return access;
                }

                ObjectStringTrimmer.TrimAllStrings(input);
                input.EmailId = input.EmailId.ToLowerInvariant();
                var user = await repository.GetUserByIdAsync(input.UserId);
                if (user is null)
                {
                    result.StatusCode = ErrorCodes.NotFound;
                    result.StatusMessage = UserManagementMessages.UserNotFound;
                    return result;
                }

                var roles = await repository.GetRoleOptionsAsync(caller.RoleId);
                input.RoleId = input.UserId == UserLimits.AdminUserId ? user.RoleId : input.RoleId;
                if (input.UserId != UserLimits.AdminUserId && !roles.Any(role => role.RoleId == input.RoleId))
                {
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = AuthMessages.RoleIdInvalid;
                    return result;
                }

                await repository.UpdateUserAsync(input, user.UserName);
                AppLogger.LogInformation(logger, null, UserManagementLogMessages.UserUpdated, input.UserId, caller.UserId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = UserManagementMessages.UserSaved;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(UpdateUserAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Activates or deactivates a portal user.
        /// </summary>
        /// <remarks>
        /// Purpose: The status toggle of the legacy UserView.aspx.
        /// Request Flow: UserController.UpdateUserStatus() -> UserService.UpdateUserStatusAsync() -> IAccessRightService, IUserRepository.
        /// Validation Details: UserStatusDTOValidator (a positive identifier).
        /// Business Logic: Right User.Users/Status. The user must exist. STATUS becomes 1 (DefaultNumber.One) or 0 (DefaultNumber.Zero). As the legacy,
        /// no user is protected (the Admin user and the caller can be deactivated; reported).
        /// Repository Interaction: IUserRepository.GetUserByIdAsync(), UpdateUserStatusAsync().
        /// Response Details: 200 UserActivated or UserDeactivated; 404 UserNotFound; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The user and the status.</param>
        /// <returns>The ResultArgs of the change.</returns>
        public async Task<ResultArgs> UpdateUserStatusAsync(UserStatusDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.Status);
                if (access.StatusCode != ErrorCodes.Success || access.ResultData is not CallerResult caller)
                {
                    return access;
                }

                if (await repository.GetUserByIdAsync(input.UserId) is null)
                {
                    result.StatusCode = ErrorCodes.NotFound;
                    result.StatusMessage = UserManagementMessages.UserNotFound;
                    return result;
                }

                int status = input.IsActive ? (int)DefaultNumber.One : (int)DefaultNumber.Zero;
                await repository.UpdateUserStatusAsync(input.UserId, status);
                AppLogger.LogInformation(logger, null, UserManagementLogMessages.UserStatusChanged, input.UserId, status, caller.UserId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = input.IsActive ? UserManagementMessages.UserActivated : UserManagementMessages.UserDeactivated;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(UpdateUserStatusAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Sets a random password for a portal user and mails it to the user.
        /// </summary>
        /// <remarks>
        /// Purpose: The Reset button of the legacy UserView.aspx (owner decision: the legacy behaviour and mail are kept).
        /// Request Flow: UserController.ResetUserPassword() -> UserService.ResetUserPasswordAsync() -> IAccessRightService, IUserRepository, ISmtpMailService.
        /// Validation Details: UserIdDTOValidator (a positive identifier).
        /// Business Logic: Right User.Users/ResetPassword. The user must exist. As the legacy: a random password (LegacyRandomPassword, 10 characters) is
        /// encrypted once and stored with PASSWORD_STATUS 0 (must change at the next sign-in); then the legacy mail (MailContents.LegacyPasswordReset)
        /// with the user name and the new password goes to the first address of EMAIL_ID, with the other addresses in copy. The password is never
        /// returned or logged. When the mail cannot be sent the password stays reset and the answer says so.
        /// Repository Interaction: IUserRepository.GetUserByIdAsync(), ResetPasswordAsync().
        /// Response Details: 200 PasswordReset; 404 UserNotFound; 503 PasswordResetMailNotSent; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The user identifier.</param>
        /// <returns>The ResultArgs of the reset.</returns>
        public async Task<ResultArgs> ResetUserPasswordAsync(UserIdDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.ResetPassword);
                if (access.StatusCode != ErrorCodes.Success || access.ResultData is not CallerResult caller)
                {
                    return access;
                }

                var user = await repository.GetUserByIdAsync(input.UserId);
                string password = LegacyRandomPassword.Generate();
                if (user is null || await repository.ResetPasswordAsync(input.UserId, passwordCipher.Encrypt(password)) == 0)
                {
                    result.StatusCode = ErrorCodes.NotFound;
                    result.StatusMessage = UserManagementMessages.UserNotFound;
                    return result;
                }

                AppLogger.LogInformation(logger, null, UserManagementLogMessages.UserPasswordReset, input.UserId, caller.UserId);
                string toAddress = ConversionHelper.FirstListValue(user.EmailId, UserListColumns.ListSeparator);
                bool sent = !string.IsNullOrWhiteSpace(toAddress) && await mailService.SendMailAsync(MailContents.LegacyPasswordResetSubject, MailContents.LegacyPasswordReset(user.UserName, password), toAddress, ConversionHelper.RemainingListValues(user.EmailId, UserListColumns.ListSeparator));
                if (!sent)
                {
                    AppLogger.LogWarning(logger, null, UserManagementLogMessages.UserPasswordMailNotSent, input.UserId);
                }

                result.StatusCode = sent ? ErrorCodes.Success : AuthErrorCodes.ServiceUnavailable;
                result.StatusMessage = sent ? UserManagementMessages.PasswordReset : UserManagementMessages.PasswordResetMailNotSent;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(ResetUserPasswordAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes an inactive portal user other than the Admin user.
        /// </summary>
        /// <remarks>
        /// Purpose: The Delete button of the legacy UserView.aspx.
        /// Request Flow: UserController.DeleteUser() -> UserService.DeleteUserAsync() -> IAccessRightService, IUserRepository.
        /// Validation Details: UserIdDTOValidator (a positive identifier).
        /// Business Logic: Right User.Users/Delete. As the legacy: USER_ID 1 is refused (AdminUserDelete), then an active user is refused
        /// (ActiveUserDelete); the status is read from the database instead of the grid.
        /// Repository Interaction: IUserRepository.GetUserByIdAsync(), DeleteUserAsync().
        /// Response Details: 200 UserDeleted; 422 AdminUserDelete or ActiveUserDelete; 404 UserNotFound; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The user identifier.</param>
        /// <returns>The ResultArgs of the delete.</returns>
        public async Task<ResultArgs> DeleteUserAsync(UserIdDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.Delete);
                if (access.StatusCode != ErrorCodes.Success || access.ResultData is not CallerResult caller)
                {
                    return access;
                }

                if (input.UserId == UserLimits.AdminUserId)
                {
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = UserManagementMessages.AdminUserDelete;
                    return result;
                }

                var user = await repository.GetUserByIdAsync(input.UserId);
                if (user is null || user.Status == (int)DefaultNumber.One)
                {
                    result.StatusCode = user is null ? ErrorCodes.NotFound : ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = user is null ? UserManagementMessages.UserNotFound : UserManagementMessages.ActiveUserDelete;
                    return result;
                }

                await repository.DeleteUserAsync(input.UserId);
                AppLogger.LogInformation(logger, null, UserManagementLogMessages.UserDeleted, input.UserId, caller.UserId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = UserManagementMessages.UserDeleted;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(DeleteUserAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion DELETE Methods
    }
}
