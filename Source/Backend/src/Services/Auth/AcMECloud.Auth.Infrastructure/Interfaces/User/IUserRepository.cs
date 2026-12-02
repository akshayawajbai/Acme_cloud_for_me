namespace AcMECloud.Auth.Infrastructure.Interfaces.User
{
    /// <summary>
    /// The portal users of admin_portal (user_info), through the existing system's user queries: the user list, the user form, status,
    /// password reset, delete and the own profile (phase Admin 02). No method returns a password.
    /// </summary>
    public interface IUserRepository
    {
        #region GET Methods

        /// <summary>
        /// Lists the portal users the signed-in user created (legacy User.FetchAll for a portal user).
        /// </summary>
        /// <returns>The users, ordered by user name; the whole list (the legacy query does not page).</returns>
        Task<List<UserListResult>> GetUsersAsync();

        /// <summary>
        /// Reads one user.
        /// </summary>
        /// <param name="userId">The identifier of the user.</param>
        /// <returns>The user without the password, or null.</returns>
        Task<UserDetailResult?> GetUserByIdAsync(int userId);

        /// <summary>
        /// Tells whether a user name is already used.
        /// </summary>
        /// <param name="userName">The user name.</param>
        /// <returns>True when a user has it.</returns>
        Task<bool> UserNameExistsAsync(string userName);

        /// <summary>
        /// Lists the roles the user form offers to a caller (legacy UserRole.FetchRole): the portal roles except the caller's own.
        /// </summary>
        /// <param name="callerRoleId">The signed-in user's role, read afresh.</param>
        /// <returns>The roles.</returns>
        Task<List<RoleResult>> GetRoleOptionsAsync(int callerRoleId);

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Adds a portal user as the legacy UserAdd.aspx does.
        /// </summary>
        /// <param name="input">The user form, already trimmed by the service.</param>
        /// <param name="encryptedPassword">The password encrypted with the existing system's scheme.</param>
        /// <returns>The number of rows added.</returns>
        Task<int> AddUserAsync(UserAddDTO input, string encryptedPassword);

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Updates a portal user as the legacy UserAdd.aspx does (no password).
        /// </summary>
        /// <param name="input">The user form, already trimmed by the service, with the role to write.</param>
        /// <param name="userName">The user's stored user name, written back unchanged.</param>
        /// <returns>The number of rows changed.</returns>
        Task<int> UpdateUserAsync(UserUpdateDTO input, string userName);

        /// <summary>
        /// Activates or deactivates a user.
        /// </summary>
        /// <param name="userId">The identifier of the user.</param>
        /// <param name="status">1 active, 0 inactive.</param>
        /// <returns>The number of rows changed.</returns>
        Task<int> UpdateUserStatusAsync(int userId, int status);

        /// <summary>
        /// Sets a new password that the user must change at the next sign-in (PASSWORD_STATUS 0).
        /// </summary>
        /// <param name="userId">The identifier of the user.</param>
        /// <param name="encryptedPassword">The new password, encrypted.</param>
        /// <returns>The number of rows changed.</returns>
        Task<int> ResetPasswordAsync(int userId, string encryptedPassword);

        /// <summary>
        /// Updates the personal fields of a user (legacy UserProfile.aspx).
        /// </summary>
        /// <param name="userId">The identifier of the signed-in user.</param>
        /// <param name="input">The profile fields, already trimmed by the service.</param>
        /// <returns>The number of rows changed.</returns>
        Task<int> UpdateProfileAsync(int userId, ProfileDTO input);

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes a user.
        /// </summary>
        /// <param name="userId">The identifier of the user.</param>
        /// <returns>The number of rows deleted.</returns>
        Task<int> DeleteUserAsync(int userId);

        #endregion DELETE Methods
    }
}
