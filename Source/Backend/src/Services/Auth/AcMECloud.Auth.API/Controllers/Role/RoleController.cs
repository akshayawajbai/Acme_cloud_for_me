namespace AcMECloud.Auth.API.Controllers.Role
{
    /// <summary>
    /// API controller of the roles of the admin portal in the Auth microservice (route api/v1/Role/{Action}, gateway /auth), phase Admin 02
    /// (legacy RoleView.aspx and RoleAdd.aspx). Every action needs the bearer token; the service also checks the action's own right of the User Role page (User.UserRoles/View, Add, Edit, Delete; ADR-016) on the
    /// server.
    /// Service Responsibility:
    /// - IRoleService applies the legacy rules and returns ResultArgs.
    /// </summary>
    /// <param name="service">The role service.</param>
    [Authorize]
    [PortalAccess(PortalName.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerModuleDoc.Auth)]
    [SwaggerTag(AuthSwaggerOperationDocs.RoleControllerDescription)]
    public class RoleController(IRoleService service): BaseController
    {
        #region GET Methods

        /// <summary>
        /// Lists the portal roles.
        /// </summary>
        /// <remarks>
        /// Purpose: The Role List page.
        /// Request Flow: Client API GET -> RoleController.GetRoles() -> IRoleService.GetRolesAsync().
        /// Validation Details: None (no input).
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IRoleService.GetRolesAsync().
        /// Response Details: ResultArgs with the roles.
        /// </remarks>
        /// <returns>The roles.</returns>
        /// <response code="200">The roles.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.UserRoles/View.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Auth.GetRoles)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.GetRolesSummary, Description = AuthSwaggerOperationDocs.GetRolesDescription)]
        public async Task<IActionResult> GetRoles()
        {
            return ApiResultArgs(await service.GetRolesAsync(), APIHttpType.HttpGet);
        }

        /// <summary>
        /// Reads one role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Role Details page (edit).
        /// Request Flow: Client API GET -> RoleController.GetRoleById() -> IRoleService.GetRoleByIdAsync().
        /// Validation Details: RoleIdDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IRoleService.GetRoleByIdAsync().
        /// Response Details: ResultArgs with the role.
        /// </remarks>
        /// <param name="input">The role identifier (query string).</param>
        /// <returns>The role.</returns>
        /// <response code="200">The role.</response>
        /// <response code="400">The identifier is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.UserRoles/View.</response>
        /// <response code="404">No such role.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Auth.GetRoleById)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.GetRoleByIdSummary, Description = AuthSwaggerOperationDocs.GetRoleByIdDescription)]
        public async Task<IActionResult> GetRoleById([FromQuery] RoleIdDTO input)
        {
            return ApiResultArgs(await service.GetRoleByIdAsync(input), APIHttpType.HttpGet);
        }

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Adds a portal role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the Role Details page (add).
        /// Request Flow: Client API POST -> RoleController.SaveRole() -> IRoleService.SaveRoleAsync().
        /// Validation Details: RoleDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IRoleService.SaveRoleAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The role name.</param>
        /// <returns>The outcome.</returns>
        /// <response code="201">The role was added.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.UserRoles/Add.</response>
        /// <response code="409">The role name is already used.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPost]
        [ActionName(ApiActionName.Auth.SaveRole)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.SaveRoleSummary, Description = AuthSwaggerOperationDocs.SaveRoleDescription)]
        public async Task<IActionResult> SaveRole([FromBody] RoleDTO input)
        {
            return ApiResultArgs(await service.SaveRoleAsync(input), APIHttpType.HttpPost);
        }

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Renames a role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the Role Details page (edit).
        /// Request Flow: Client API PUT -> RoleController.UpdateRole() -> IRoleService.UpdateRoleAsync().
        /// Validation Details: RoleUpdateDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IRoleService.UpdateRoleAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The role and its new name.</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The role was renamed.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.UserRoles/Edit.</response>
        /// <response code="404">No such role.</response>
        /// <response code="409">The role name is already used.</response>
        /// <response code="422">The role is locked.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPut]
        [ActionName(ApiActionName.Auth.UpdateRole)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.UpdateRoleSummary, Description = AuthSwaggerOperationDocs.UpdateRoleDescription)]
        public async Task<IActionResult> UpdateRole([FromBody] RoleUpdateDTO input)
        {
            return ApiResultArgs(await service.UpdateRoleAsync(input), APIHttpType.HttpPut);
        }

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes a role.
        /// </summary>
        /// <remarks>
        /// Purpose: The Delete action of the Role List page.
        /// Request Flow: Client API DELETE -> RoleController.DeleteRole() -> IRoleService.DeleteRoleAsync().
        /// Validation Details: RoleIdDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IRoleService.DeleteRoleAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The role identifier (query string).</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The role was deleted.</response>
        /// <response code="400">The identifier is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.UserRoles/Delete.</response>
        /// <response code="404">No such role.</response>
        /// <response code="409">Users or rights use the role.</response>
        /// <response code="422">The role is locked.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpDelete]
        [ActionName(ApiActionName.Auth.DeleteRole)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.DeleteRoleSummary, Description = AuthSwaggerOperationDocs.DeleteRoleDescription)]
        public async Task<IActionResult> DeleteRole([FromQuery] RoleIdDTO input)
        {
            return ApiResultArgs(await service.DeleteRoleAsync(input), APIHttpType.HttpDelete);
        }

        #endregion DELETE Methods
    }
}
