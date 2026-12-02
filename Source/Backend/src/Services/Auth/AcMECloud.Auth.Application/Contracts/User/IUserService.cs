namespace AcMECloud.Auth.Application.Contracts.User
{
    /// <summary>
    /// The portal user management of the admin portal (legacy UserView.aspx and UserAdd.aspx, phase Admin 02): list, read, user name check,
    /// role options, add, update, activate / deactivate, reset password and delete. Every method needs its own right of the User page (User.Users: View to read, Add, Edit, Status, ResetPassword, Delete; ADR-016).
    /// </summary>
    public interface IUserService
    {
        #region GET Methods

        /// <summary>
        /// Lists the portal users the signed-in user created.
        /// </summary>
        /// <returns>The ResultArgs with the list of UserListResult.</returns>
        Task<ResultArgs> GetUsersAsync();

        /// <summary>
        /// Reads one portal user, without the password.
        /// </summary>
        /// <param name="input">The user identifier.</param>
        /// <returns>The ResultArgs with the UserDetailResult.</returns>
        Task<ResultArgs> GetUserByIdAsync(UserIdDTO input);

        /// <summary>
        /// Tells whether a user name is already used.
        /// </summary>
        /// <param name="input">The user name.</param>
        /// <returns>The ResultArgs of the check.</returns>
        Task<ResultArgs> CheckUserNameAsync(AccountUserNameDTO input);

        /// <summary>
        /// Lists the roles the user form offers to the signed-in user.
        /// </summary>
        /// <returns>The ResultArgs with the list of RoleResult.</returns>
        Task<ResultArgs> GetRoleOptionsAsync();

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Adds a portal user.
        /// </summary>
        /// <param name="input">The user form with the password.</param>
        /// <returns>The ResultArgs of the save.</returns>
        Task<ResultArgs> SaveUserAsync(UserAddDTO input);

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Updates a portal user, without the password.
        /// </summary>
        /// <param name="input">The user form.</param>
        /// <returns>The ResultArgs of the update.</returns>
        Task<ResultArgs> UpdateUserAsync(UserUpdateDTO input);

        /// <summary>
        /// Activates or deactivates a portal user.
        /// </summary>
        /// <param name="input">The user and the status.</param>
        /// <returns>The ResultArgs of the change.</returns>
        Task<ResultArgs> UpdateUserStatusAsync(UserStatusDTO input);

        /// <summary>
        /// Sets a random password for a portal user and mails it to the user.
        /// </summary>
        /// <param name="input">The user identifier.</param>
        /// <returns>The ResultArgs of the reset.</returns>
        Task<ResultArgs> ResetUserPasswordAsync(UserIdDTO input);

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes an inactive portal user other than the Admin user.
        /// </summary>
        /// <param name="input">The user identifier.</param>
        /// <returns>The ResultArgs of the delete.</returns>
        Task<ResultArgs> DeleteUserAsync(UserIdDTO input);

        #endregion DELETE Methods
    }
}
