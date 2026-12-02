namespace AcMECloud.Auth.Application.Contracts.UserRights
{
    /// <summary>
    /// The rights per role of the admin portal on AcMECloud's dynamic menu (ADR-016): the roles whose rights can be set, the menu with its rights,
    /// the rights a role holds and the save. Reading needs the right User.UserRights/View, saving User.UserRights/Save.
    /// </summary>
    public interface IUserRightsService
    {
        #region GET Methods

        /// <summary>
        /// Lists the roles whose rights can be set (the portal roles; the Admin role holds every right and is not listed).
        /// </summary>
        /// <returns>The ResultArgs with the roles.</returns>
        Task<ResultArgs> GetRightsRolesAsync();

        /// <summary>
        /// Reads the admin portal's active menu entries and their active rights (the User Rights tree).
        /// </summary>
        /// <returns>The ResultArgs with the menu and its rights.</returns>
        Task<ResultArgs> GetMenuRightsAsync();

        /// <summary>
        /// Lists the identifiers of the menu rights a role holds.
        /// </summary>
        /// <param name="input">The role.</param>
        /// <returns>The ResultArgs with the MENU_RIGHT_IDs.</returns>
        Task<ResultArgs> GetRightsByRoleAsync(RoleIdDTO input);

        #endregion GET Methods

        #region PUT Methods

        /// <summary>
        /// Replaces the menu rights a role holds.
        /// </summary>
        /// <param name="input">The role and every menu right it is to hold.</param>
        /// <returns>The ResultArgs with the API message.</returns>
        Task<ResultArgs> SaveRightsByRoleAsync(RoleRightsDTO input);

        #endregion PUT Methods
    }
}
