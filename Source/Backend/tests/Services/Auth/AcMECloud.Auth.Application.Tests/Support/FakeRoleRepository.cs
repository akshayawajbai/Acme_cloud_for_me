namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Hand-written IRoleRepository over in-memory roles; a write can be made to throw a given exception (for the database refusals).
    /// </summary>
    public sealed class FakeRoleRepository: IRoleRepository
    {
        /// <summary>Gets the stored roles (the portal list).</summary>
        public List<RoleListResult> Roles { get; } = [];

        /// <summary>Gets the roles only GetRoleByIdAsync knows (for example the Admin role, not in the portal list).</summary>
        public List<RoleListResult> OtherRoles { get; } = [];

        /// <summary>Gets or sets a value indicating whether every call throws.</summary>
        public bool Throws { get; set; }

        /// <summary>Gets or sets the exception every write throws, or null.</summary>
        public Exception? WriteException { get; set; }

        /// <summary>Gets the writes, as "Add:name", "Update:id:name" or "Delete:id".</summary>
        public List<string> Writes { get; } = [];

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

        /// <summary>
        /// Throws <see cref="WriteException"/> when set.
        /// </summary>
        private void ThrowOnWrite()
        {
            ThrowIfAsked();
            if (WriteException is not null)
            {
                throw WriteException;
            }
        }

        /// <summary>Returns copies of <see cref="Roles"/>.</summary>
        /// <returns>The roles.</returns>
        public Task<List<RoleListResult>> GetRolesAsync()
        {
            ThrowIfAsked();
            return Task.FromResult(Roles.Select(role => new RoleListResult { RoleId = role.RoleId, RoleName = role.RoleName }).ToList());
        }

        /// <summary>Returns a copy of the role.</summary>
        /// <param name="roleId">The role.</param>
        /// <returns>The role, or null.</returns>
        public Task<RoleListResult?> GetRoleByIdAsync(int roleId)
        {
            ThrowIfAsked();
            var role = Roles.Concat(OtherRoles).FirstOrDefault(candidate => candidate.RoleId == roleId);
            return Task.FromResult(role is null ? null : new RoleListResult { RoleId = role.RoleId, RoleName = role.RoleName });
        }

        /// <summary>Records the add.</summary>
        /// <param name="roleName">The name.</param>
        /// <returns>1.</returns>
        public Task<int> AddRoleAsync(string roleName)
        {
            ThrowOnWrite();
            Writes.Add("Add:" + roleName);
            return Task.FromResult(1);
        }

        /// <summary>Records the rename.</summary>
        /// <param name="roleId">The role.</param>
        /// <param name="roleName">The name.</param>
        /// <returns>1.</returns>
        public Task<int> UpdateRoleAsync(int roleId, string roleName)
        {
            ThrowOnWrite();
            Writes.Add("Update:" + roleId + ":" + roleName);
            return Task.FromResult(1);
        }

        /// <summary>Records the delete.</summary>
        /// <param name="roleId">The role.</param>
        /// <returns>1.</returns>
        public Task<int> DeleteRoleAsync(int roleId)
        {
            ThrowOnWrite();
            Writes.Add("Delete:" + roleId);
            return Task.FromResult(1);
        }
    }
}
