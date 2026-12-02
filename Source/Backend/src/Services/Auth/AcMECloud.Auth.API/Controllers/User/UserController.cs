namespace AcMECloud.Auth.API.Controllers.User
{
    /// <summary>
    /// API controller of the portal users of the admin portal in the Auth microservice (route api/v1/User/{Action}, gateway /auth), phase
    /// Admin 02 (legacy UserView.aspx and UserAdd.aspx). Every action needs the bearer token; the service also checks the action's own right of the User page (User.Users/View, Add, Edit, Status, ResetPassword, Delete; ADR-016)
    /// on the server.
    /// Service Responsibility:
    /// - IUserService applies the legacy rules and returns ResultArgs.
    /// </summary>
    /// <param name="service">The user service.</param>
    [Authorize]
    [PortalAccess(PortalName.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerModuleDoc.Auth)]
    [SwaggerTag(AuthSwaggerOperationDocs.UserControllerDescription)]
    public class UserController(IUserService service): BaseController
    {
        #region GET Methods

        /// <summary>
        /// Lists the portal users created by the signed-in user.
        /// </summary>
        /// <remarks>
        /// Purpose: The User List page.
        /// Request Flow: Client API GET -> UserController.GetUsers() -> IUserService.GetUsersAsync().
        /// Validation Details: None (no input).
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserService.GetUsersAsync().
        /// Response Details: ResultArgs with the list.
        /// </remarks>
        /// <returns>The users.</returns>
        /// <response code="200">The users (the whole list; the legacy query does not page).</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.Users/View.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Auth.GetUsers)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.GetUsersSummary, Description = AuthSwaggerOperationDocs.GetUsersDescription)]
        public async Task<IActionResult> GetUsers()
        {
            return ApiResultArgs(await service.GetUsersAsync(), APIHttpType.HttpGet);
        }

        /// <summary>
        /// Reads one portal user.
        /// </summary>
        /// <remarks>
        /// Purpose: The User Details page (edit).
        /// Request Flow: Client API GET -> UserController.GetUserById() -> IUserService.GetUserByIdAsync().
        /// Validation Details: UserIdDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserService.GetUserByIdAsync().
        /// Response Details: ResultArgs with the user (never the password).
        /// </remarks>
        /// <param name="input">The user identifier (query string).</param>
        /// <returns>The user.</returns>
        /// <response code="200">The user.</response>
        /// <response code="400">The identifier is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.Users/View.</response>
        /// <response code="404">No such user.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Auth.GetUserById)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.GetUserByIdSummary, Description = AuthSwaggerOperationDocs.GetUserByIdDescription)]
        public async Task<IActionResult> GetUserById([FromQuery] UserIdDTO input)
        {
            return ApiResultArgs(await service.GetUserByIdAsync(input), APIHttpType.HttpGet);
        }

        /// <summary>
        /// Tells whether a user name is free.
        /// </summary>
        /// <remarks>
        /// Purpose: The user name box of the User Details page (add).
        /// Request Flow: Client API GET -> UserController.CheckUserName() -> IUserService.CheckUserNameAsync().
        /// Validation Details: AccountUserNameDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserService.CheckUserNameAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The user name (query string).</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The user name is free.</response>
        /// <response code="400">The user name is empty or too long.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.Users/View.</response>
        /// <response code="409">The user name is already used.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Auth.CheckUserName)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.CheckUserNameSummary, Description = AuthSwaggerOperationDocs.CheckUserNameDescription)]
        public async Task<IActionResult> CheckUserName([FromQuery] AccountUserNameDTO input)
        {
            return ApiResultArgs(await service.CheckUserNameAsync(input), APIHttpType.HttpGet);
        }

        /// <summary>
        /// Lists the roles the user form offers.
        /// </summary>
        /// <remarks>
        /// Purpose: The Role box of the User Details page.
        /// Request Flow: Client API GET -> UserController.GetRoleOptions() -> IUserService.GetRoleOptionsAsync().
        /// Validation Details: None (no input).
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserService.GetRoleOptionsAsync().
        /// Response Details: ResultArgs with the roles.
        /// </remarks>
        /// <returns>The roles.</returns>
        /// <response code="200">The roles.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.Users/View.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Auth.GetRoleOptions)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.GetRoleOptionsSummary, Description = AuthSwaggerOperationDocs.GetRoleOptionsDescription)]
        public async Task<IActionResult> GetRoleOptions()
        {
            return ApiResultArgs(await service.GetRoleOptionsAsync(), APIHttpType.HttpGet);
        }

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Adds a portal user.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the User Details page (add).
        /// Request Flow: Client API POST -> UserController.SaveUser() -> IUserService.SaveUserAsync().
        /// Validation Details: UserAddDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserService.SaveUserAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The user form with the password.</param>
        /// <returns>The outcome.</returns>
        /// <response code="201">The user was added.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.Users/Add.</response>
        /// <response code="409">The user name is already used.</response>
        /// <response code="422">The role is not one of the role options.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPost]
        [ActionName(ApiActionName.Auth.SaveUser)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.SaveUserSummary, Description = AuthSwaggerOperationDocs.SaveUserDescription)]
        public async Task<IActionResult> SaveUser([FromBody] UserAddDTO input)
        {
            return ApiResultArgs(await service.SaveUserAsync(input), APIHttpType.HttpPost);
        }

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Updates a portal user.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the User Details page (edit).
        /// Request Flow: Client API PUT -> UserController.UpdateUser() -> IUserService.UpdateUserAsync().
        /// Validation Details: UserUpdateDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserService.UpdateUserAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The user form.</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The user was updated.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.Users/Edit.</response>
        /// <response code="404">No such user.</response>
        /// <response code="422">The role is not one of the role options.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPut]
        [ActionName(ApiActionName.Auth.UpdateUser)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.UpdateUserSummary, Description = AuthSwaggerOperationDocs.UpdateUserDescription)]
        public async Task<IActionResult> UpdateUser([FromBody] UserUpdateDTO input)
        {
            return ApiResultArgs(await service.UpdateUserAsync(input), APIHttpType.HttpPut);
        }

        /// <summary>
        /// Activates or deactivates a portal user.
        /// </summary>
        /// <remarks>
        /// Purpose: The status toggle of the User List page.
        /// Request Flow: Client API PUT -> UserController.UpdateUserStatus() -> IUserService.UpdateUserStatusAsync().
        /// Validation Details: UserStatusDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserService.UpdateUserStatusAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The user and the status.</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The status was set.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.Users/Status.</response>
        /// <response code="404">No such user.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPut]
        [ActionName(ApiActionName.Auth.UpdateUserStatus)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.UpdateUserStatusSummary, Description = AuthSwaggerOperationDocs.UpdateUserStatusDescription)]
        public async Task<IActionResult> UpdateUserStatus([FromBody] UserStatusDTO input)
        {
            return ApiResultArgs(await service.UpdateUserStatusAsync(input), APIHttpType.HttpPut);
        }

        /// <summary>
        /// Resets a portal user's password and mails it.
        /// </summary>
        /// <remarks>
        /// Purpose: The Reset Password action of the User List page.
        /// Request Flow: Client API PUT -> UserController.ResetUserPassword() -> IUserService.ResetUserPasswordAsync().
        /// Validation Details: UserIdDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserService.ResetUserPasswordAsync().
        /// Response Details: ResultArgs with the API message (never the password).
        /// </remarks>
        /// <param name="input">The user identifier.</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The password was reset and mailed.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.Users/ResetPassword.</response>
        /// <response code="404">No such user.</response>
        /// <response code="503">The password was reset but the mail could not be sent.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPut]
        [ActionName(ApiActionName.Auth.ResetUserPassword)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.ResetUserPasswordSummary, Description = AuthSwaggerOperationDocs.ResetUserPasswordDescription)]
        public async Task<IActionResult> ResetUserPassword([FromBody] UserIdDTO input)
        {
            return ApiResultArgs(await service.ResetUserPasswordAsync(input), APIHttpType.HttpPut);
        }

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes an inactive portal user.
        /// </summary>
        /// <remarks>
        /// Purpose: The Delete action of the User List page.
        /// Request Flow: Client API DELETE -> UserController.DeleteUser() -> IUserService.DeleteUserAsync().
        /// Validation Details: UserIdDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IUserService.DeleteUserAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The user identifier (query string).</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The user was deleted.</response>
        /// <response code="400">The identifier is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold the right User.Users/Delete.</response>
        /// <response code="404">No such user.</response>
        /// <response code="422">The Admin user or an active user.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpDelete]
        [ActionName(ApiActionName.Auth.DeleteUser)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.DeleteUserSummary, Description = AuthSwaggerOperationDocs.DeleteUserDescription)]
        public async Task<IActionResult> DeleteUser([FromQuery] UserIdDTO input)
        {
            return ApiResultArgs(await service.DeleteUserAsync(input), APIHttpType.HttpDelete);
        }

        #endregion DELETE Methods
    }
}
