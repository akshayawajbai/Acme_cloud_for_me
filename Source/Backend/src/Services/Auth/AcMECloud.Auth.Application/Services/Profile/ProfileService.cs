namespace AcMECloud.Auth.Application.Services.Profile
{
    /// <summary>
    /// The signed-in user's own profile, phase Admin 02 (Doc/Migration/Admin/02-Users-Roles-Rights): the legacy UserProfile.aspx (My Account) on
    /// the existing admin_portal users. The user is always the signed-in user (UserContextData), never a value of the request, and must still be
    /// active. Change Password is Authentication/ChangePassword (phase Admin 01).
    /// </summary>
    /// <param name="repository">The portal users of admin_portal.</param>
    /// <param name="accessRight">The server-side access check.</param>
    /// <param name="userContext">The signed-in user.</param>
    /// <param name="logger">The logger.</param>
    public class ProfileService(IUserRepository repository, IAccessRightService accessRight, UserContextData userContext, ILogger<ProfileService> logger): IProfileService
    {
        #region GET Methods

        /// <summary>
        /// Reads the signed-in user's profile.
        /// </summary>
        /// <remarks>
        /// Purpose: The form of the legacy UserProfile.aspx (SetUserSource).
        /// Request Flow: ProfileController.GetMyProfile() -> ProfileService.GetMyProfileAsync() -> IAccessRightService, IUserRepository.GetUserByIdAsync().
        /// Validation Details: None (no input).
        /// Business Logic: Signed in and active (IAccessRightService.CheckSignedInAsync). Only the profile fields are answered (the role and the
        /// status as text, read only); never the password.
        /// Repository Interaction: IUserRepository.GetUserByIdAsync() (legacy User.Fetch).
        /// Response Details: 200 with ProfileResult; 401 (no token, unknown or inactive user); 500 on an exception (logged).
        /// </remarks>
        /// <returns>The ResultArgs with the profile.</returns>
        public async Task<ResultArgs> GetMyProfileAsync()
        {
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckSignedInAsync();
                var user = access.StatusCode == ErrorCodes.Success ? await repository.GetUserByIdAsync(userContext.UserId) : null;
                if (user is null)
                {
                    result.StatusCode = ErrorCodes.UnAuthorized;
                    result.StatusMessage = ErrorMessages.UnAuthorized;
                    return result;
                }

                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = new ProfileResult { UserName = user.UserName, FirstName = user.FirstName, LastName = user.LastName, Address = user.Address, CountryCode = user.CountryCode, ContactNo = user.ContactNo, EmailId = user.EmailId, Notes = user.Notes, UserRole = user.UserRole, UserStatus = user.UserStatus };
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(GetMyProfileAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion GET Methods

        #region PUT Methods

        /// <summary>
        /// Updates the signed-in user's profile.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the legacy UserProfile.aspx.
        /// Request Flow: ProfileController.UpdateMyProfile() -> ProfileService.UpdateMyProfileAsync() -> IAccessRightService, IUserRepository.UpdateProfileAsync().
        /// Validation Details: ProfileDTOValidator (the legacy profile rules).
        /// Business Logic: Signed in and active. As the legacy, texts are trimmed and the e-mail lower-cased; the row is the signed-in user's.
        /// Repository Interaction: IUserRepository.UpdateProfileAsync() (legacy User.Profile).
        /// Response Details: 200 ProfileUpdated; 401 (no token, unknown or inactive user, or no row changed); 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The profile fields.</param>
        /// <returns>The ResultArgs of the update.</returns>
        public async Task<ResultArgs> UpdateMyProfileAsync(ProfileDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckSignedInAsync();
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                ObjectStringTrimmer.TrimAllStrings(input);
                input.EmailId = input.EmailId.ToLowerInvariant();
                int rows = await repository.UpdateProfileAsync(userContext.UserId, input);
                if (rows == 0)
                {
                    result.StatusCode = ErrorCodes.UnAuthorized;
                    result.StatusMessage = ErrorMessages.UnAuthorized;
                    return result;
                }

                AppLogger.LogInformation(logger, null, UserManagementLogMessages.ProfileUpdated, userContext.UserId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = UserManagementMessages.ProfileUpdated;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, UserManagementLogMessages.OperationFailed, nameof(UpdateMyProfileAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion PUT Methods
    }
}
