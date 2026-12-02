namespace AcMECloud.Auth.API.Controllers.UserRights
{
    /// <summary>
    /// API controller of the rights per role of the admin portal in the Auth microservice (route api/v1/UserRights/{Action}, gateway /auth), on
    /// AcMECloud's dynamic menu (ADR-016). Every action needs the bearer token; the service also checks the right on the server: reading
    /// User.UserRights/View, saving User.UserRights/Save.
    /// Service Responsibility:
    /// - IUserRightsService applies the legacy rules and returns ResultArgs.
    /// </summary>
    /// <param name="service">The rights service.</param>
    [Authorize]
    [PortalAccess(PortalName.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerModuleDoc.Auth)]
    [SwaggerTag(AuthSwaggerOperationDocs.UserRightsControllerDescription)]
    public class UserRightsController(IUserRightsService service): BaseController
    {
        #region GET Methods

        /// <summary>
        /// Lists the roles of the User Rights tree.
        /// </summary>
        /// <remarks>
        /// Purpose: The role list of the User Rights page.
        /// Request Flow: Client API GET -> UserRightsController.GetRightsRoles() -> IUserRightsService.GetRightsRolesAsync().
        /// Validation Details: None (no input).
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserRightsService.GetRightsRolesAsync().
        /// Response Details: ResultArgs with the roles.
        /// </remarks>
        /// <returns>The roles.</returns>
        /// <response code="200">The roles.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.UserRights/View.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Auth.GetRightsRoles)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.GetRightsRolesSummary, Description = AuthSwaggerOperationDocs.GetRightsRolesDescription)]
        public async Task<IActionResult> GetRightsRoles()
        {
            return ApiResultArgs(await service.GetRightsRolesAsync(), APIHttpType.HttpGet);
        }

        /// <summary>
        /// Reads the admin portal's menu and the access rights of each page.
        /// </summary>
        /// <remarks>
        /// Purpose: The tree of the User Rights page.
        /// Request Flow: Client API GET -> UserRightsController.GetMenuRights() -> IUserRightsService.GetMenuRightsAsync().
        /// Validation Details: None (no input).
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserRightsService.GetMenuRightsAsync().
        /// Response Details: ResultArgs with { menus, rights }.
        /// </remarks>
        /// <returns>The menu and its rights.</returns>
        /// <response code="200">The menu entries and their rights.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.UserRights/View.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Auth.GetMenuRights)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.GetMenuRightsSummary, Description = AuthSwaggerOperationDocs.GetMenuRightsDescription)]
        public async Task<IActionResult> GetMenuRights()
        {
            return ApiResultArgs(await service.GetMenuRightsAsync(), APIHttpType.HttpGet);
        }

        /// <summary>
        /// Lists the menu rights a role holds.
        /// </summary>
        /// <remarks>
        /// Purpose: The ticks of the User Rights page for the selected role.
        /// Request Flow: Client API GET -> UserRightsController.GetRightsByRole() -> IUserRightsService.GetRightsByRoleAsync().
        /// Validation Details: RoleIdDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserRightsService.GetRightsByRoleAsync().
        /// Response Details: ResultArgs with the MENU_RIGHT_IDs.
        /// </remarks>
        /// <param name="input">The role identifier (query string).</param>
        /// <returns>The identifiers of the rights the role holds.</returns>
        /// <response code="200">The identifiers of the rights the role holds.</response>
        /// <response code="400">The identifier is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.UserRights/View.</response>
        /// <response code="422">The role is not one of the rights tree's roles.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Auth.GetRightsByRole)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.GetRightsByRoleSummary, Description = AuthSwaggerOperationDocs.GetRightsByRoleDescription)]
        public async Task<IActionResult> GetRightsByRole([FromQuery] RoleIdDTO input)
        {
            return ApiResultArgs(await service.GetRightsByRoleAsync(input), APIHttpType.HttpGet);
        }

        #endregion GET Methods

        #region PUT Methods

        /// <summary>
        /// Replaces the menu rights a role holds.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the User Rights page.
        /// Request Flow: Client API PUT -> UserRightsController.SaveRightsByRole() -> IUserRightsService.SaveRightsByRoleAsync().
        /// Validation Details: RoleRightsDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserRightsService.SaveRightsByRoleAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The role and every menu right it is to hold.</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The rights were saved.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.UserRights/Save.</response>
        /// <response code="422">The role is not one of the rights tree's roles, or a menu right is not an active right of the menu.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPut]
        [ActionName(ApiActionName.Auth.SaveRightsByRole)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.SaveRightsByRoleSummary, Description = AuthSwaggerOperationDocs.SaveRightsByRoleDescription)]
        public async Task<IActionResult> SaveRightsByRole([FromBody] RoleRightsDTO input)
        {
            return ApiResultArgs(await service.SaveRightsByRoleAsync(input), APIHttpType.HttpPut);
        }

        #endregion PUT Methods
    }
}
