namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Hand-written ISignInUserSource over in-memory portal users: matches the encrypted password like the existing UserAuthenticate query
    /// (active users only), and records the password updates.
    /// </summary>
    public sealed class FakeSignInUserSource: ISignInUserSource
    {
        /// <summary>
        /// One in-memory portal user.
        /// </summary>
        public sealed class PortalUser
        {
            /// <summary>Gets or sets the user identifier.</summary>
            public int UserId { get; set; }

            /// <summary>Gets or sets the user name.</summary>
            public string UserName { get; set; } = string.Empty;

            /// <summary>Gets or sets the stored (encrypted) password.</summary>
            public string EncryptedPassword { get; set; } = string.Empty;

            /// <summary>Gets or sets a value indicating whether the user is active (STATUS = 1).</summary>
            public bool Active { get; set; } = true;

            /// <summary>Gets or sets a value indicating whether the password must be changed (PASSWORD_STATUS = 0).</summary>
            public bool MustChangePassword { get; set; }

            /// <summary>Gets or sets the role identifier.</summary>
            public int RoleId { get; set; }

            /// <summary>Gets or sets the e-mail address.</summary>
            public string? EmailId { get; set; }

            /// <summary>Gets or sets user_info.HEAD_OFFICE_CODE.</summary>
            public string HeadOfficeCode { get; set; } = string.Empty;

            /// <summary>Gets or sets user_info.BRANCH_CODE.</summary>
            public string BranchCode { get; set; } = string.Empty;
        }

        /// <summary>Gets the users.</summary>
        public List<PortalUser> Users { get; } = [];

        /// <summary>Gets the rights every role is allowed.</summary>
        public List<SessionRightResult> Rights { get; } = [];

        /// <summary>Gets the menu entries every role sees.</summary>
        public List<SessionMenuEntryResult> Menu { get; } = [];

        /// <summary>Gets the menu reads asked for: the role and whether it holds every right, in order.</summary>
        public List<(int RoleId, bool AllRights)> MenuAsked { get; } = [];

        /// <summary>Gets the roles and Admin flags the session rights were asked for, in order.</summary>
        public List<(int RoleId, bool AllRights)> RightsAsked { get; } = [];

        /// <summary>Gets the encrypted passwords asked for by FindByCredentialsAsync, in order.</summary>
        public List<string> PasswordsTried { get; } = [];

        /// <summary>
        /// Finds an active user by user name and encrypted password.
        /// </summary>
        /// <param name="userName">The user name.</param>
        /// <param name="encryptedPassword">The encrypted password.</param>
        /// <returns>The user, or null.</returns>
        public Task<SignInUserResult?> FindByCredentialsAsync(string userName, string encryptedPassword)
        {
            PasswordsTried.Add(encryptedPassword);
            var user = Users.FirstOrDefault(candidate => candidate.Active && string.Equals(candidate.UserName, userName, StringComparison.OrdinalIgnoreCase) && candidate.EncryptedPassword == encryptedPassword);
            return Task.FromResult(user is null ? null : new SignInUserResult { UserId = user.UserId, UserName = user.UserName, RoleId = user.RoleId, RoleName = "Role " + user.RoleId, Email = user.EmailId ?? string.Empty, MustChangePassword = user.MustChangePassword, Roles = [new SessionRoleResult { RoleId = user.RoleId, RoleName = "Role " + user.RoleId }], HeadOfficeCode = user.HeadOfficeCode, BranchCode = user.BranchCode });
        }

        /// <summary>
        /// Reads an active user by identifier (an inactive user counts as not found, as the portal source does).
        /// </summary>
        /// <param name="userId">The identifier.</param>
        /// <returns>The user, or null.</returns>
        public Task<SignInUserResult?> GetByIdAsync(int userId)
        {
            var user = Users.FirstOrDefault(candidate => candidate.UserId == userId && candidate.Active);
            return Task.FromResult(user is null ? null : new SignInUserResult { UserId = user.UserId, UserName = user.UserName, RoleId = user.RoleId, RoleName = "Role " + user.RoleId, Roles = [new SessionRoleResult { RoleId = user.RoleId, RoleName = "Role " + user.RoleId }], HeadOfficeCode = user.HeadOfficeCode, BranchCode = user.BranchCode });
        }

        /// <summary>
        /// Returns <see cref="Menu"/> and records the role and whether it holds every right.
        /// </summary>
        /// <param name="roleId">The role.</param>
        /// <param name="allRights">True for the Admin role.</param>
        /// <returns>The menu.</returns>
        public Task<List<SessionMenuEntryResult>> GetMenuAsync(int roleId, bool allRights)
        {
            MenuAsked.Add((roleId, allRights));
            return Task.FromResult(Menu.ToList());
        }

        /// <summary>
        /// Returns <see cref="Rights"/> and records the role and the Admin flag asked for.
        /// </summary>
        /// <param name="roleId">The role.</param>
        /// <param name="allRights">True for the Admin role.</param>
        /// <returns>The rights.</returns>
        public Task<List<SessionRightResult>> GetRightsAsync(int roleId, bool allRights)
        {
            RightsAsked.Add((roleId, allRights));
            return Task.FromResult(Rights.ToList());
        }

        /// <summary>
        /// Finds an active user by user name.
        /// </summary>
        /// <param name="userName">The user name.</param>
        /// <returns>The user, or null.</returns>
        public Task<ResetUserResult?> FindResetUserAsync(string userName)
        {
            var user = Users.FirstOrDefault(candidate => candidate.Active && string.Equals(candidate.UserName, userName, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(user is null ? null : new ResetUserResult { UserId = user.UserId, EmailId = user.EmailId });
        }

        /// <summary>
        /// Tells whether the encrypted password is the user's.
        /// </summary>
        /// <param name="userId">The user.</param>
        /// <param name="encryptedPassword">The encrypted password.</param>
        /// <returns>True when it matches.</returns>
        public Task<bool> IsCurrentPasswordAsync(int userId, string encryptedPassword)
        {
            return Task.FromResult(Users.Any(candidate => candidate.UserId == userId && candidate.EncryptedPassword == encryptedPassword));
        }

        /// <summary>
        /// Stores the new encrypted password and clears the must-change flag.
        /// </summary>
        /// <param name="userId">The user.</param>
        /// <param name="encryptedPassword">The encrypted password.</param>
        /// <returns>The rows changed.</returns>
        public Task<int> UpdatePasswordAsync(int userId, string encryptedPassword)
        {
            var user = Users.FirstOrDefault(candidate => candidate.UserId == userId);
            if (user is null)
            {
                return Task.FromResult(0);
            }

            user.EncryptedPassword = encryptedPassword;
            user.MustChangePassword = false;
            return Task.FromResult(1);
        }

    }
}
