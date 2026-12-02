namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Hand-written IUserRightsRepository over an in-memory menu: the roles, the menu entries and activities of the tree, and the rights each role
    /// has (its access levels, acme_role_menu, and its allowed activities, acme_role_menu_right).
    /// </summary>
    public sealed class FakeUserRightsRepository: IUserRightsRepository
    {
        /// <summary>Gets the roles of the tree.</summary>
        public List<RoleResult> Roles { get; } = [];

        /// <summary>Gets the menu and its activities.</summary>
        public MenuRightsResult Menu { get; } = new();

        /// <summary>Gets the access levels each role has: role identifier to its acme_role_menu rows.</summary>
        public Dictionary<int, List<RoleMenuAccessResult>> Levels { get; } = [];

        /// <summary>Gets the activities each role is allowed: role identifier to MENU_RIGHT_IDs.</summary>
        public Dictionary<int, List<int>> Held { get; } = [];

        /// <summary>Gets the saves asked for: the body and the saver, in order.</summary>
        public List<(RoleRightsDTO Input, int CreatedBy)> Saves { get; } = [];

        /// <summary>Gets or sets a value indicating whether every call throws.</summary>
        public bool Throws { get; set; }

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

        /// <summary>Returns <see cref="Roles"/>.</summary>
        /// <returns>The roles.</returns>
        public Task<List<RoleResult>> GetRightsRolesAsync()
        {
            ThrowIfAsked();
            return Task.FromResult(Roles);
        }

        /// <summary>Returns <see cref="Menu"/>.</summary>
        /// <returns>The menu and its activities.</returns>
        public Task<MenuRightsResult> GetMenuRightsAsync()
        {
            ThrowIfAsked();
            return Task.FromResult(Menu);
        }

        /// <summary>Returns the role's access levels and its allowed activities, ascending.</summary>
        /// <param name="roleId">The role.</param>
        /// <returns>The rights of the role.</returns>
        public Task<RoleRightsResult> GetRightsByRoleAsync(int roleId)
        {
            ThrowIfAsked();
            return Task.FromResult(new RoleRightsResult
            {
                Menus = [.. Levels.GetValueOrDefault(roleId, []).OrderBy(level => level.MenuId)],
                MenuRightIds = [.. Held.GetValueOrDefault(roleId, []).Order()],
            });
        }

        /// <summary>Replaces the role's access levels (Deny keeps no row) and activities, and records the save.</summary>
        /// <param name="input">The role, its access levels and its activities.</param>
        /// <param name="createdBy">The saver.</param>
        /// <returns>The rows removed and added together.</returns>
        public Task<int> ReplaceRoleRightsAsync(RoleRightsDTO input, int createdBy)
        {
            ArgumentNullException.ThrowIfNull(input);
            ThrowIfAsked();
            int removed = Levels.GetValueOrDefault(input.RoleId, []).Count + Held.GetValueOrDefault(input.RoleId, []).Count;
            Levels[input.RoleId] = [.. input.Menus.Where(menu => menu.AccessLevel > 0).Select(menu => new RoleMenuAccessResult { MenuId = menu.MenuId, AccessLevel = menu.AccessLevel })];
            Held[input.RoleId] = [.. input.MenuRightIds];
            Saves.Add((input, createdBy));
            return Task.FromResult(removed + Levels[input.RoleId].Count + input.MenuRightIds.Count);
        }
    }
}
