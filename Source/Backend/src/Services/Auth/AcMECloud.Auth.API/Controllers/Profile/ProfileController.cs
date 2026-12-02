namespace AcMECloud.Auth.API.Controllers.Profile
{
    /// <summary>
    /// API controller of the signed-in user's own profile in the Auth microservice (route api/v1/Profile/{Action}, gateway /auth), phase Admin 02
    /// (legacy UserProfile.aspx, My Account). Every action needs the bearer token; no right is needed, but the service refuses an unknown or
    /// inactive user.
    /// Service Responsibility:
    /// - IProfileService applies the legacy rules and returns ResultArgs.
    /// </summary>
    /// <param name="service">The profile service.</param>
    [Authorize]
    [PortalAccess(PortalName.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerModuleDoc.Auth)]
    [SwaggerTag(AuthSwaggerOperationDocs.ProfileControllerDescription)]
    public class ProfileController(IProfileService service): BaseController
    {
        #region GET Methods

        /// <summary>
        /// Reads the signed-in user's profile.
        /// </summary>
        /// <remarks>
        /// Purpose: The My Profile page.
        /// Request Flow: Client API GET -> ProfileController.GetMyProfile() -> IProfileService.GetMyProfileAsync().
        /// Validation Details: None (no input).
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IProfileService.GetMyProfileAsync().
        /// Response Details: ResultArgs with the profile.
        /// </remarks>
        /// <returns>The profile.</returns>
        /// <response code="200">The profile.</response>
        /// <response code="401">No valid token, or the user is unknown or inactive.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Auth.GetMyProfile)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.GetMyProfileSummary, Description = AuthSwaggerOperationDocs.GetMyProfileDescription)]
        public async Task<IActionResult> GetMyProfile()
        {
            return ApiResultArgs(await service.GetMyProfileAsync(), APIHttpType.HttpGet);
        }

        #endregion GET Methods

        #region PUT Methods

        /// <summary>
        /// Updates the signed-in user's profile.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the My Profile page.
        /// Request Flow: Client API PUT -> ProfileController.UpdateMyProfile() -> IProfileService.UpdateMyProfileAsync().
        /// Validation Details: ProfileDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IProfileService.UpdateMyProfileAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The profile fields.</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The profile was updated.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">No valid token, or the user is unknown or inactive.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPut]
        [ActionName(ApiActionName.Auth.UpdateMyProfile)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.UpdateMyProfileSummary, Description = AuthSwaggerOperationDocs.UpdateMyProfileDescription)]
        public async Task<IActionResult> UpdateMyProfile([FromBody] ProfileDTO input)
        {
            return ApiResultArgs(await service.UpdateMyProfileAsync(input), APIHttpType.HttpPut);
        }

        #endregion PUT Methods
    }
}
