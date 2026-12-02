namespace AcMECloud.Auth.Application.Contracts.Role
{
    /// <summary>
    /// The role management of the admin portal (legacy RoleView.aspx and RoleAdd.aspx, phase Admin 02): list, read, add, rename and delete. Every
    /// method needs its own right of the User Role page (User.UserRoles: View to read, Add, Edit, Delete; ADR-016).
    /// </summary>
    public interface IRoleService
    {
        #region GET Methods

        /// <summary>
        /// Lists the portal roles.
        /// </summary>
        /// <returns>The ResultArgs with the list of RoleListResult.</returns>
        Task<ResultArgs> GetRolesAsync();

        /// <summary>
        /// Reads one role.
        /// </summary>
        /// <param name="input">The role identifier.</param>
        /// <returns>The ResultArgs with the RoleListResult.</returns>
        Task<ResultArgs> GetRoleByIdAsync(RoleIdDTO input);

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Adds a portal role.
        /// </summary>
        /// <param name="input">The role name.</param>
        /// <returns>The ResultArgs of the save.</returns>
        Task<ResultArgs> SaveRoleAsync(RoleDTO input);

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Renames a role.
        /// </summary>
        /// <param name="input">The role and its new name.</param>
        /// <returns>The ResultArgs of the rename.</returns>
        Task<ResultArgs> UpdateRoleAsync(RoleUpdateDTO input);

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes a role.
        /// </summary>
        /// <param name="input">The role identifier.</param>
        /// <returns>The ResultArgs of the delete.</returns>
        Task<ResultArgs> DeleteRoleAsync(RoleIdDTO input);

        #endregion DELETE Methods
    }
}
