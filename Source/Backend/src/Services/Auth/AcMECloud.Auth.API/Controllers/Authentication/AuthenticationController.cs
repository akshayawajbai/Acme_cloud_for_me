namespace AcMECloud.Auth.API.Controllers.Authentication
{
    /// <summary>
    /// API controller of the sign-in of AcMECloud in the Auth microservice (route api/v1/Authentication/{Action}, gateway /auth).
    /// The class requires a valid token; SignIn, ExchangeSsoCode, ForgotPassword, SendResetCode, VerifyResetCode and ResetPassword are anonymous
    /// on purpose, because the caller has no session yet (the sso-login app and a portal's /sso hand-off). ChangePassword and SwitchRole need the
    /// bearer token.
    /// Service Responsibility:
    /// - IAuthenticationService applies the sign-in rules and returns ResultArgs.
    /// </summary>
    /// <param name="service">The sign-in service.</param>
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerModuleDoc.Auth)]
    [SwaggerTag(AuthSwaggerOperationDocs.AuthenticationControllerDescription)]
    public class AuthenticationController(IAuthenticationService service): BaseController
    {
        #region POST Methods

        /// <summary>
        /// Signs a user in.
        /// </summary>
        /// <remarks>
        /// Purpose: The sign-in of the sso-login app. Anonymous: the user has no session yet.
        /// Request Flow: Client API POST -> AuthenticationController.SignIn() -> IAuthenticationService.SignInAsync() -> ISignInUserSource.
        /// Validation Details: SignInDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IAuthenticationService.SignInAsync().
        /// Response Details: ResultArgs with the portal, the one-time code and its expiry (200), or 401, 503 or 500.
        /// </remarks>
        /// <param name="input">The head-office code ("portal" for the admin portal), the user name and the password.</param>
        /// <returns>The portal and the one-time code.</returns>
        /// <response code="200">Signed in; the answer carries the portal and the one-time code.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">Unknown head-office code, unknown or inactive user, or wrong password.</response>
        /// <response code="503">A real head-office code: the head-office sign-in is not available yet.</response>
        /// <response code="500">Internal server error occurred.</response>
        [AllowAnonymous]
        [HttpPost]
        [ActionName(ApiActionName.Auth.SignIn)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.SignInSummary, Description = AuthSwaggerOperationDocs.SignInDescription)]
        public async Task<IActionResult> SignIn([FromBody] SignInDTO input)
        {
            return ApiResultArgs(await service.SignInAsync(input), APIHttpType.HttpPost);
        }

        /// <summary>
        /// Exchanges the one-time code of the SSO hand-off for the portal's session.
        /// </summary>
        /// <remarks>
        /// Purpose: The /sso hand-off of a portal. Anonymous: the portal has no session yet.
        /// Request Flow: Client API POST -> AuthenticationController.ExchangeSsoCode() -> IAuthenticationService.ExchangeSsoCodeAsync() -> ISsoCodeStore.
        /// Validation Details: ExchangeSsoCodeDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IAuthenticationService.ExchangeSsoCodeAsync().
        /// Response Details: ResultArgs with the session (200), or 401 or 500.
        /// </remarks>
        /// <param name="input">The code and the portal.</param>
        /// <returns>The session: token, expiry, user, roles and menu.</returns>
        /// <response code="200">The session of the portal.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">The code is not valid, used, expired or for another portal.</response>
        /// <response code="500">Internal server error occurred.</response>
        [AllowAnonymous]
        [HttpPost]
        [ActionName(ApiActionName.Auth.ExchangeSsoCode)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.ExchangeSsoCodeSummary, Description = AuthSwaggerOperationDocs.ExchangeSsoCodeDescription)]
        public async Task<IActionResult> ExchangeSsoCode([FromBody] ExchangeSsoCodeDTO input)
        {
            return ApiResultArgs(await service.ExchangeSsoCodeAsync(input), APIHttpType.HttpPost);
        }

        /// <summary>
        /// Forgot password, step 1: checks the user name.
        /// </summary>
        /// <remarks>
        /// Purpose: The Forgot Password page of sso-login (legacy ForgotPassword.aspx). Anonymous: the user cannot sign in.
        /// Request Flow: Client API POST -> AuthenticationController.ForgotPassword() -> IAuthenticationService.ForgotPasswordAsync().
        /// Validation Details: AccountUserNameDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IAuthenticationService.ForgotPasswordAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The user name.</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The user name exists; the user chooses SMS or e-mail next.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="422">No active user has this user name.</response>
        [AllowAnonymous]
        [HttpPost]
        [ActionName(ApiActionName.Auth.ForgotPassword)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.ForgotPasswordSummary, Description = AuthSwaggerOperationDocs.ForgotPasswordDescription)]
        public async Task<IActionResult> ForgotPassword([FromBody] AccountUserNameDTO input)
        {
            return ApiResultArgs(await service.ForgotPasswordAsync(input), APIHttpType.HttpPost);
        }

        /// <summary>
        /// Forgot password, step 2: sends a 4-digit confirmation code by SMS or e-mail.
        /// </summary>
        /// <remarks>
        /// Purpose: The SMS / Email choice and the resend button of the Forgot Password page. Anonymous: the user cannot sign in.
        /// Request Flow: Client API POST -> AuthenticationController.SendResetCode() -> IAuthenticationService.SendResetCodeAsync().
        /// Validation Details: SendResetCodeDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IAuthenticationService.SendResetCodeAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The user name and the channel.</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The code was sent.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="422">No active user has this user name.</response>
        /// <response code="503">SMS is not available yet, or the mail could not be sent.</response>
        [AllowAnonymous]
        [HttpPost]
        [ActionName(ApiActionName.Auth.SendResetCode)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.SendResetCodeSummary, Description = AuthSwaggerOperationDocs.SendResetCodeDescription)]
        public async Task<IActionResult> SendResetCode([FromBody] SendResetCodeDTO input)
        {
            return ApiResultArgs(await service.SendResetCodeAsync(input), APIHttpType.HttpPost);
        }

        /// <summary>
        /// Forgot password, step 3: checks the confirmation code.
        /// </summary>
        /// <remarks>
        /// Purpose: The confirmation code box of the Forgot Password page. Anonymous: the user cannot sign in.
        /// Request Flow: Client API POST -> AuthenticationController.VerifyResetCode() -> IAuthenticationService.VerifyResetCodeAsync().
        /// Validation Details: VerifyResetCodeDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IAuthenticationService.VerifyResetCodeAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The user name and the code.</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The code matches.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="422">The code is wrong or expired.</response>
        [AllowAnonymous]
        [HttpPost]
        [ActionName(ApiActionName.Auth.VerifyResetCode)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.VerifyResetCodeSummary, Description = AuthSwaggerOperationDocs.VerifyResetCodeDescription)]
        public async Task<IActionResult> VerifyResetCode([FromBody] VerifyResetCodeDTO input)
        {
            return ApiResultArgs(await service.VerifyResetCodeAsync(input), APIHttpType.HttpPost);
        }

        /// <summary>
        /// Forgot password, step 4: sets the new password after a verified code.
        /// </summary>
        /// <remarks>
        /// Purpose: The Set Password button of the Forgot Password page. Anonymous: the verified code replaces the session.
        /// Request Flow: Client API POST -> AuthenticationController.ResetPassword() -> IAuthenticationService.ResetPasswordAsync().
        /// Validation Details: ResetPasswordDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IAuthenticationService.ResetPasswordAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The user name, the verified code and the new password typed twice.</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The password was changed.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="422">The code was not verified, is wrong or expired.</response>
        [AllowAnonymous]
        [HttpPost]
        [ActionName(ApiActionName.Auth.ResetPassword)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.ResetPasswordSummary, Description = AuthSwaggerOperationDocs.ResetPasswordDescription)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO input)
        {
            return ApiResultArgs(await service.ResetPasswordAsync(input), APIHttpType.HttpPost);
        }

        /// <summary>
        /// Changes the signed-in user's password.
        /// </summary>
        /// <remarks>
        /// Purpose: The Change Password page of the portal (legacy ChangePassword.aspx), also the forced change after sign-in. Signed in only.
        /// Request Flow: Client API POST -> AuthenticationController.ChangePassword() -> IAuthenticationService.ChangePasswordAsync().
        /// Validation Details: ChangePasswordDTOValidator runs before the action.
        /// Business Logic: None at the controller level; the user is the signed-in user, read by the service.
        /// Service Interaction: Calls IAuthenticationService.ChangePasswordAsync().
        /// Response Details: ResultArgs with the API message.
        /// </remarks>
        /// <param name="input">The current password and the new password typed twice.</param>
        /// <returns>The outcome.</returns>
        /// <response code="200">The password was changed.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">The caller is not signed in.</response>
        /// <response code="422">The current password is wrong.</response>
        [HttpPost]
        [PortalAccess(PortalName.Admin, PortalName.HeadOffice)]
        [ActionName(ApiActionName.Auth.ChangePassword)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.ChangePasswordSummary, Description = AuthSwaggerOperationDocs.ChangePasswordDescription)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO input)
        {
            return ApiResultArgs(await service.ChangePasswordAsync(input), APIHttpType.HttpPost);
        }

        /// <summary>
        /// Issues a new session for another role of the signed-in user.
        /// </summary>
        /// <remarks>
        /// Purpose: The role switch of the portal's account menu. Needs the bearer token.
        /// Request Flow: Client API POST -> AuthenticationController.SwitchRole() -> IAuthenticationService.SwitchRoleAsync() -> ISignInUserSource.
        /// Validation Details: SwitchRoleDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IAuthenticationService.SwitchRoleAsync().
        /// Response Details: ResultArgs with the new session (200), or 401, 403, 503 or 500.
        /// </remarks>
        /// <param name="input">The role to switch to.</param>
        /// <returns>The new session.</returns>
        /// <response code="200">The session for the role.</response>
        /// <response code="400">The body is invalid.</response>
        /// <response code="401">No valid token, or the user is unknown.</response>
        /// <response code="403">The role is not assigned to the user.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPost]
        [PortalAccess(PortalName.Admin, PortalName.HeadOffice)]
        [ActionName(ApiActionName.Auth.SwitchRole)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.SwitchRoleSummary, Description = AuthSwaggerOperationDocs.SwitchRoleDescription)]
        public async Task<IActionResult> SwitchRole([FromBody] SwitchRoleDTO input)
        {
            return ApiResultArgs(await service.SwitchRoleAsync(input), APIHttpType.HttpPost);
        }

        /// <summary>
        /// Reads the signed-in user's current menu and rights again from the database.
        /// </summary>
        /// <remarks>
        /// Purpose: The portal refreshes its menu and rights, so a change on the User Rights page applies without a new sign-in. Needs the bearer token.
        /// Request Flow: Client API GET -> AuthenticationController.GetMyAccess() -> IAuthenticationService.GetMyAccessAsync() -> ISignInUserSource.
        /// Validation Details: None (no input; the user and role come from the token and are checked against the database).
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls IAuthenticationService.GetMyAccessAsync().
        /// Response Details: ResultArgs with the menu, AllRights and the rights (200), or 401 or 500.
        /// </remarks>
        /// <returns>The current menu and rights.</returns>
        /// <response code="200">The menu and rights of the session's role.</response>
        /// <response code="401">No valid token, or the user or role is no longer valid.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [PortalAccess(PortalName.Admin, PortalName.HeadOffice)]
        [ActionName(ApiActionName.Auth.GetMyAccess)]
        [SwaggerOperation(Summary = AuthSwaggerOperationDocs.GetMyAccessSummary, Description = AuthSwaggerOperationDocs.GetMyAccessDescription)]
        public async Task<IActionResult> GetMyAccess()
        {
            return ApiResultArgs(await service.GetMyAccessAsync(), APIHttpType.HttpGet);
        }

        #endregion POST Methods
    }
}
