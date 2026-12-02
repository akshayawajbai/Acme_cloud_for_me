namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Hand-written IAccessRightRepository: the callers and the menu rights (role, menu code, right code) the test sets up.
    /// </summary>
    public sealed class FakeAccessRightRepository: IAccessRightRepository
    {
        /// <summary>Gets the users the repository knows, by identifier.</summary>
        public Dictionary<int, CallerResult> Callers { get; } = [];

        /// <summary>Gets the rights held, as "roleId/menuCode/rightCode".</summary>
        public HashSet<string> Rights { get; } = [];

        /// <summary>Gets or sets a value indicating whether every call throws.</summary>
        public bool Throws { get; set; }

        /// <summary>Gets the number of right checks asked for.</summary>
        public int RightChecks { get; private set; }

        /// <summary>Gets the last right asked for, as "menuCode/rightCode" (null before the first check).</summary>
        public string? LastCheck { get; private set; }

        /// <summary>
        /// Adds an active user with a role.
        /// </summary>
        /// <param name="userId">The user.</param>
        /// <param name="roleId">The role.</param>
        public void AddCaller(int userId, int roleId)
        {
            Callers[userId] = new CallerResult { UserId = userId, RoleId = roleId, Status = 1 };
        }

        /// <summary>
        /// Grants a right to a role.
        /// </summary>
        /// <param name="roleId">The role.</param>
        /// <param name="menuCode">The menu code (RightsCodes, for example User.Users).</param>
        /// <param name="rightCode">The right code (RightsCodes, for example Add).</param>
        public void Grant(int roleId, string menuCode, string rightCode)
        {
            Rights.Add(roleId + "/" + menuCode + "/" + rightCode);
        }

        /// <summary>
        /// Returns the user, or throws when <see cref="Throws"/>.
        /// </summary>
        /// <param name="userId">The user.</param>
        /// <returns>The user, or null.</returns>
        public Task<CallerResult?> GetCallerAsync(int userId)
        {
            if (Throws)
            {
                throw new InvalidOperationException("database down");
            }

            return Task.FromResult(Callers.GetValueOrDefault(userId));
        }

        /// <summary>
        /// Tells whether the right was granted.
        /// </summary>
        /// <param name="roleId">The role.</param>
        /// <param name="moduleCode">The menu code.</param>
        /// <param name="activityCode">The right code.</param>
        /// <returns>True when granted.</returns>
        public Task<bool> HasRoleRightAsync(int roleId, string moduleCode, string activityCode)
        {
            RightChecks++;
            LastCheck = moduleCode + "/" + activityCode;
            return Task.FromResult(Rights.Contains(roleId + "/" + moduleCode + "/" + activityCode));
        }
    }
}
