namespace AcMECloud.Administration.Application.Tests.Support
{
    /// <summary>
    /// Hand-written IAccessRightRepository: the rights granted per role, and the session users the tests sign in with (the access check takes
    /// the user and the role from the session, UserContextData, never from the database).
    /// </summary>
    public sealed class FakeAccessRightRepository: IAccessRightRepository
    {
        private readonly HashSet<string> _grants = [];

        /// <summary>Gets the session users by USER_ID.</summary>
        public Dictionary<int, UserDetails> Sessions { get; } = [];

        /// <summary>Gets the number of right checks made.</summary>
        public int RightChecks { get; private set; }

        /// <summary>Gets or sets a value indicating whether every call throws.</summary>
        public bool Throws { get; set; }

        /// <summary>
        /// Adds a session user, as the token of a signed-in user carries it.
        /// </summary>
        /// <param name="userId">The USER_ID.</param>
        /// <param name="roleId">The ROLE_ID.</param>
        public void AddCaller(int userId, int roleId)
        {
            Sessions[userId] = new UserDetails { UserId = userId, RoleId = roleId, UserName = $"user{userId}", HeadOfficeCode = "portal", BranchCode = string.Empty, IsActive = true };
        }

        /// <summary>
        /// Builds the user context of a request signed in as a session user; an empty context (no token) for an unknown identifier.
        /// </summary>
        /// <param name="userId">The USER_ID, or 0 for no token.</param>
        /// <returns>The user context.</returns>
        public UserContextData Session(int userId)
        {
            return Sessions.TryGetValue(userId, out var user) ? new UserContextData { UserId = user.UserId, RoleId = user.RoleId, Portal = "Admin", UserDetails = [user] } : new UserContextData();
        }

        /// <summary>
        /// Grants a right to a role.
        /// </summary>
        /// <param name="roleId">The role.</param>
        /// <param name="moduleCode">The menu code.</param>
        /// <param name="activityCode">The right code.</param>
        public void Grant(int roleId, string moduleCode, string activityCode)
        {
            _grants.Add($"{roleId}|{moduleCode}|{activityCode}");
        }

        /// <summary>Tells whether the right was granted.</summary>
        /// <param name="roleId">The role.</param>
        /// <param name="moduleCode">The menu code.</param>
        /// <param name="activityCode">The right code.</param>
        /// <returns>True when granted.</returns>
        public Task<bool> HasRoleRightAsync(int roleId, string moduleCode, string activityCode)
        {
            RightChecks++;
            return Throws ? throw new InvalidOperationException(nameof(HasRoleRightAsync)) : Task.FromResult(_grants.Contains($"{roleId}|{moduleCode}|{activityCode}"));
        }
    }
}
