namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Hand-written IUserRepository over in-memory users; records every write so a test can check what would be stored.
    /// </summary>
    public sealed class FakeUserRepository: IUserRepository
    {
        /// <summary>Gets the stored users.</summary>
        public List<UserDetailResult> Users { get; } = [];

        /// <summary>Gets the rows the list answers.</summary>
        public List<UserListResult> List { get; } = [];

        /// <summary>Gets the role options answered for any caller role.</summary>
        public List<RoleResult> RoleOptions { get; } = [];

        /// <summary>Gets or sets a value indicating whether every call throws.</summary>
        public bool Throws { get; set; }

        /// <summary>Gets the caller role passed to the last GetRoleOptionsAsync.</summary>
        public int? LastOptionsRoleId { get; private set; }

        /// <summary>Gets the added users with their encrypted password.</summary>
        public List<(UserAddDTO Input, string EncryptedPassword)> Added { get; } = [];

        /// <summary>Gets the updates with the user name written.</summary>
        public List<(UserUpdateDTO Input, string UserName)> Updated { get; } = [];

        /// <summary>Gets the status changes.</summary>
        public List<(int UserId, int Status)> StatusChanges { get; } = [];

        /// <summary>Gets the password resets with the encrypted password.</summary>
        public List<(int UserId, string EncryptedPassword)> Resets { get; } = [];

        /// <summary>Gets the profile updates.</summary>
        public List<(int UserId, ProfileDTO Input)> ProfileUpdates { get; } = [];

        /// <summary>Gets the deleted users.</summary>
        public List<int> Deleted { get; } = [];

        /// <summary>
        /// Throws when <see cref="Throws"/>.
        /// </summary>
        private void ThrowIfAsked()
        {
            if (Throws)
            {
                throw new InvalidOperationException("database down");
            }
        }

        /// <summary>Returns <see cref="List"/>.</summary>
        /// <returns>The rows.</returns>
        public Task<List<UserListResult>> GetUsersAsync()
        {
            ThrowIfAsked();
            return Task.FromResult(List);
        }

        /// <summary>Returns the stored user.</summary>
        /// <param name="userId">The user.</param>
        /// <returns>The user, or null.</returns>
        public Task<UserDetailResult?> GetUserByIdAsync(int userId)
        {
            ThrowIfAsked();
            return Task.FromResult(Users.FirstOrDefault(user => user.UserId == userId));
        }

        /// <summary>Tells whether a stored user has the name, without case.</summary>
        /// <param name="userName">The name.</param>
        /// <returns>True when used.</returns>
        public Task<bool> UserNameExistsAsync(string userName)
        {
            ThrowIfAsked();
            return Task.FromResult(Users.Any(user => string.Equals(user.UserName, userName, StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>Returns <see cref="RoleOptions"/> and records the caller role.</summary>
        /// <param name="callerRoleId">The caller role.</param>
        /// <returns>The roles.</returns>
        public Task<List<RoleResult>> GetRoleOptionsAsync(int callerRoleId)
        {
            ThrowIfAsked();
            LastOptionsRoleId = callerRoleId;
            return Task.FromResult(RoleOptions);
        }

        /// <summary>Records the add.</summary>
        /// <param name="input">The form.</param>
        /// <param name="encryptedPassword">The encrypted password.</param>
        /// <returns>1.</returns>
        public Task<int> AddUserAsync(UserAddDTO input, string encryptedPassword)
        {
            ThrowIfAsked();
            Added.Add((input, encryptedPassword));
            return Task.FromResult(1);
        }

        /// <summary>Records the update.</summary>
        /// <param name="input">The form.</param>
        /// <param name="userName">The user name written.</param>
        /// <returns>1.</returns>
        public Task<int> UpdateUserAsync(UserUpdateDTO input, string userName)
        {
            ThrowIfAsked();
            Updated.Add((input, userName));
            return Task.FromResult(1);
        }

        /// <summary>Records the status change.</summary>
        /// <param name="userId">The user.</param>
        /// <param name="status">The status.</param>
        /// <returns>1.</returns>
        public Task<int> UpdateUserStatusAsync(int userId, int status)
        {
            ThrowIfAsked();
            StatusChanges.Add((userId, status));
            return Task.FromResult(1);
        }

        /// <summary>Records the reset.</summary>
        /// <param name="userId">The user.</param>
        /// <param name="encryptedPassword">The encrypted password.</param>
        /// <returns>1 when the user exists, otherwise 0.</returns>
        public Task<int> ResetPasswordAsync(int userId, string encryptedPassword)
        {
            ThrowIfAsked();
            Resets.Add((userId, encryptedPassword));
            return Task.FromResult(Users.Any(user => user.UserId == userId) ? 1 : 0);
        }

        /// <summary>Records the profile update.</summary>
        /// <param name="userId">The user.</param>
        /// <param name="input">The profile.</param>
        /// <returns>1 when the user exists, otherwise 0.</returns>
        public Task<int> UpdateProfileAsync(int userId, ProfileDTO input)
        {
            ThrowIfAsked();
            ProfileUpdates.Add((userId, input));
            return Task.FromResult(Users.Any(user => user.UserId == userId) ? 1 : 0);
        }

        /// <summary>Records the delete.</summary>
        /// <param name="userId">The user.</param>
        /// <returns>1.</returns>
        public Task<int> DeleteUserAsync(int userId)
        {
            ThrowIfAsked();
            Deleted.Add(userId);
            return Task.FromResult(1);
        }
    }
}
