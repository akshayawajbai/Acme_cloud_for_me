namespace AcMECloud.Auth.Infrastructure.Interfaces.Authentication
{
    /// <summary>
    /// The users who can sign in: the portal users of the existing admin_portal database (ADR-010), read and written
    /// through the existing system's queries (QueryText.cs). Implemented by PortalSignInUserSource (phase Admin 01). Every password value passed
    /// here is already encrypted with ILegacyPasswordCipher; none is ever returned.
    /// </summary>
    public interface ISignInUserSource
    {
        #region GET Methods

        /// <summary>
        /// Finds the active portal user with this user name and encrypted password.
        /// </summary>
        /// <remarks>
        /// Purpose: Check the credentials of a sign-in.
        /// Request Flow: IAuthenticationService.SignInAsync() -> ISignInUserSource.FindByCredentialsAsync().
        /// Repository Interaction: QueryText.UserAuthenticate with USER_NAME, PASSWORD and STATUS = 1 (active).
        /// Response Details: The user (portal Admin, the user's single role), or null when no active user matches.
        /// </remarks>
        /// <param name="userName">The user name as typed.</param>
        /// <param name="encryptedPassword">The password encrypted as the existing system stores it.</param>
        /// <returns>The user, or null.</returns>
        Task<SignInUserResult?> FindByCredentialsAsync(string userName, string encryptedPassword);

        /// <summary>
        /// Reads an active user afresh by identifier.
        /// </summary>
        /// <remarks>
        /// Purpose: Re-read the user and the role instead of trusting the token (role switch, Change Password).
        /// Request Flow: IAuthenticationService.SwitchRoleAsync() / ChangePasswordAsync() -> ISignInUserSource.GetByIdAsync().
        /// Repository Interaction: QueryText.UserFetch with USER_ID.
        /// Response Details: The user, or null when there is no such user or the user is not active (STATUS is not 1).
        /// </remarks>
        /// <param name="userId">The identifier of the user.</param>
        /// <returns>The user, or null.</returns>
        Task<SignInUserResult?> GetByIdAsync(int userId);

        /// <summary>
        /// Reads the menu entries of the admin portal a role may see.
        /// </summary>
        /// <remarks>
        /// Purpose: The menu sent with a session, from AcMECloud's menu tables (ADR-016: acme_menu, acme_menu_right, acme_role_menu_right).
        /// Repository Interaction: QueryText.MenuFetchByRole; the whole active menu when allRights is true, else the entries whose View right the
        /// role holds and their top-level menus.
        /// Response Details: The entries in their order (KIND 1 a top-level menu, 2 a submenu; ACCESS_RIGHT 1 when the role holds more than View).
        /// </remarks>
        /// <param name="roleId">The identifier of the role.</param>
        /// <param name="allRights">True when the role holds every right (the Admin role).</param>
        /// <returns>The menu entries the role may see.</returns>
        Task<List<SessionMenuEntryResult>> GetMenuAsync(int roleId, bool allRights);

        /// <summary>
        /// Reads the rights a role holds on the admin portal's menu.
        /// </summary>
        /// <remarks>
        /// Purpose: The rights sent with a session (ADR-016).
        /// Repository Interaction: QueryText.MenuRightFetchCodesByRole with ROLE_ID, the admin portal and ALL_RIGHTS.
        /// Response Details: The rights as menu code (ModuleCode) and right code (ActivityCode): View for every page shown, then every allowed activity
        /// of a page at Read/Write.
        /// </remarks>
        /// <param name="roleId">The identifier of the role.</param>
        /// <param name="allRights">True when the role holds every right (the Admin role).</param>
        /// <returns>The rights the role holds.</returns>
        Task<List<SessionRightResult>> GetRightsAsync(int roleId, bool allRights);

        /// <summary>
        /// Finds the user of a forgot-password request.
        /// </summary>
        /// <remarks>
        /// Purpose: Check the user name and read where the confirmation code can be sent.
        /// Repository Interaction: QueryText.UserFetchUserId with USER_NAME (users whose STATUS is not 0).
        /// Response Details: The user's identifier, mobile number and e-mail address, or null.
        /// </remarks>
        /// <param name="userName">The user name as typed.</param>
        /// <returns>The user, or null.</returns>
        Task<ResetUserResult?> FindResetUserAsync(string userName);

        /// <summary>
        /// Tells whether an encrypted password is the user's current one.
        /// </summary>
        /// <remarks>
        /// Purpose: The current-password check of Change Password.
        /// Repository Interaction: QueryText.UserCheckOldPassword with PASSWORD and USER_ID.
        /// Response Details: True when the password matches.
        /// </remarks>
        /// <param name="userId">The identifier of the signed-in user.</param>
        /// <param name="encryptedPassword">The current password, encrypted.</param>
        /// <returns>True when it is the user's password.</returns>
        Task<bool> IsCurrentPasswordAsync(int userId, string encryptedPassword);

        #endregion GET Methods

        #region PUT Methods

        /// <summary>
        /// Sets a user's password by identifier and marks it as set by the user.
        /// </summary>
        /// <remarks>
        /// Purpose: Change Password (and the forced change after sign-in), and the last step of Forgot Password (by the USER_ID of the user name).
        /// Repository Interaction: QueryText.UserResetPassword with PASSWORD, PASSWORD_STATUS = 1 and USER_ID.
        /// Response Details: The number of rows changed.
        /// </remarks>
        /// <param name="userId">The identifier of the signed-in user.</param>
        /// <param name="encryptedPassword">The new password, encrypted.</param>
        /// <returns>The number of rows changed.</returns>
        Task<int> UpdatePasswordAsync(int userId, string encryptedPassword);

        #endregion PUT Methods
    }
}
