namespace AcMECloud.Auth.API.Tests.Controllers.Authentication
{
    /// <summary>
    /// Tests for <see cref="AuthenticationController"/>: each action is a POST, calls its service method once with the bound DTO and turns the
    /// ResultArgs status into the HTTP answer; the class requires a token, the six pre-sign-in actions are anonymous, and Change Password and
    /// Switch Role need the token.
    /// </summary>
    public sealed class AuthenticationControllerTests
    {
        private readonly FakeAuthenticationService _service = new();

        /// <summary>
        /// Gets the method of an action by name.
        /// </summary>
        private static MethodInfo Action(string name)
        {
            return typeof(AuthenticationController).GetMethod(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly) ?? throw new InvalidOperationException(name);
        }

        [Fact]
        public void Class_RequiresAToken()
        {
            Assert.NotNull(typeof(AuthenticationController).GetCustomAttribute<AuthorizeAttribute>());
        }

        [Theory]
        [InlineData(nameof(AuthenticationController.SignIn), ApiActionName.Auth.SignIn)]
        [InlineData(nameof(AuthenticationController.ExchangeSsoCode), ApiActionName.Auth.ExchangeSsoCode)]
        [InlineData(nameof(AuthenticationController.ForgotPassword), ApiActionName.Auth.ForgotPassword)]
        [InlineData(nameof(AuthenticationController.SendResetCode), ApiActionName.Auth.SendResetCode)]
        [InlineData(nameof(AuthenticationController.VerifyResetCode), ApiActionName.Auth.VerifyResetCode)]
        [InlineData(nameof(AuthenticationController.ResetPassword), ApiActionName.Auth.ResetPassword)]
        public void PreSignInActions_AreAnonymousPosts(string method, string actionName)
        {
            var action = Action(method);
            Assert.NotNull(action.GetCustomAttribute<AllowAnonymousAttribute>());
            Assert.NotNull(action.GetCustomAttribute<HttpPostAttribute>());
            Assert.Equal(actionName, action.GetCustomAttribute<ActionNameAttribute>()?.Name);
        }

        [Theory]
        [InlineData(nameof(AuthenticationController.ChangePassword), ApiActionName.Auth.ChangePassword)]
        [InlineData(nameof(AuthenticationController.SwitchRole), ApiActionName.Auth.SwitchRole)]
        public void SignedInActions_ArePostsThatNeedTheToken(string method, string actionName)
        {
            var action = Action(method);
            Assert.Null(action.GetCustomAttribute<AllowAnonymousAttribute>());
            Assert.NotNull(action.GetCustomAttribute<HttpPostAttribute>());
            Assert.Equal(actionName, action.GetCustomAttribute<ActionNameAttribute>()?.Name);
        }

        [Fact]
        public async Task SignIn_Success_CallsTheServiceOnceAndAnswers200()
        {
            var input = new SignInDTO { HeadOfficeCode = AuthenticationLimits.PortalHeadOfficeCode, UserName = "admin", Password = "x" };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Success, StatusMessage = AuthMessages.SignedIn };
            var answer = await new AuthenticationController(_service).SignIn(input);
            Assert.IsType<OkObjectResult>(answer);
            Assert.Equal([nameof(IAuthenticationService.SignInAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task SignIn_Refused_Answers401WithTheEnvelope()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnAuthorized, StatusMessage = AuthMessages.InvalidCredentials };
            var answer = await new AuthenticationController(_service).SignIn(new SignInDTO());
            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(answer);
            Assert.Equal(AuthMessages.InvalidCredentials, Assert.IsType<ResultArgs>(unauthorized.Value).StatusMessage);
        }

        [Fact]
        public async Task SignIn_HeadOfficeCode_Answers503()
        {
            _service.Result = new ResultArgs { StatusCode = AuthErrorCodes.ServiceUnavailable, StatusMessage = AuthMessages.SignInNotAvailable };
            var answer = await new AuthenticationController(_service).SignIn(new SignInDTO());
            Assert.Equal(503, Assert.IsType<ObjectResult>(answer).StatusCode);
        }

        [Fact]
        public async Task ExchangeSsoCode_CallsTheServiceOnceWithTheBody()
        {
            var input = new ExchangeSsoCodeDTO { Code = "c", Portal = SsoPortals.Admin };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Success };
            var answer = await new AuthenticationController(_service).ExchangeSsoCode(input);
            Assert.IsType<OkObjectResult>(answer);
            Assert.Equal([nameof(IAuthenticationService.ExchangeSsoCodeAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task ForgotPassword_UnknownUser_Answers422AndCallsTheServiceOnce()
        {
            var input = new AccountUserNameDTO { UserName = "nobody" };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnprocessableEntity, StatusMessage = AuthMessages.UserNameIncorrect };
            var answer = await new AuthenticationController(_service).ForgotPassword(input);
            Assert.IsType<UnprocessableEntityObjectResult>(answer);
            Assert.Equal([nameof(IAuthenticationService.ForgotPasswordAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task SendResetCode_Sent_Answers200AndCallsTheServiceOnce()
        {
            var input = new SendResetCodeDTO { UserName = "admin", Channel = ResetCodeChannels.Email };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Success, StatusMessage = AuthMessages.ResetCodeSent };
            var answer = await new AuthenticationController(_service).SendResetCode(input);
            Assert.IsType<OkObjectResult>(answer);
            Assert.Equal([nameof(IAuthenticationService.SendResetCodeAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task SendResetCode_SmsNotAvailable_Answers503()
        {
            _service.Result = new ResultArgs { StatusCode = AuthErrorCodes.ServiceUnavailable, StatusMessage = AuthMessages.SmsNotAvailable };
            var answer = await new AuthenticationController(_service).SendResetCode(new SendResetCodeDTO());
            Assert.Equal(503, Assert.IsType<ObjectResult>(answer).StatusCode);
        }

        [Fact]
        public async Task VerifyResetCode_WrongCode_Answers422AndCallsTheServiceOnce()
        {
            var input = new VerifyResetCodeDTO { UserName = "admin", Code = "1234" };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnprocessableEntity, StatusMessage = AuthMessages.ResetCodeIncorrect };
            var answer = await new AuthenticationController(_service).VerifyResetCode(input);
            Assert.IsType<UnprocessableEntityObjectResult>(answer);
            Assert.Equal([nameof(IAuthenticationService.VerifyResetCodeAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task ResetPassword_Success_Answers200AndCallsTheServiceOnce()
        {
            var input = new ResetPasswordDTO { UserName = "admin", Code = "1234" };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Success, StatusMessage = AuthMessages.PasswordChanged };
            var answer = await new AuthenticationController(_service).ResetPassword(input);
            Assert.IsType<OkObjectResult>(answer);
            Assert.Equal([nameof(IAuthenticationService.ResetPasswordAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task ChangePassword_WrongCurrentPassword_Answers422AndCallsTheServiceOnce()
        {
            var input = new ChangePasswordDTO { CurrentPassword = "x" };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnprocessableEntity, StatusMessage = AuthMessages.CurrentPasswordIncorrect };
            var answer = await new AuthenticationController(_service).ChangePassword(input);
            Assert.IsType<UnprocessableEntityObjectResult>(answer);
            Assert.Equal([nameof(IAuthenticationService.ChangePasswordAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task ChangePassword_NotSignedIn_Answers401()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnAuthorized, StatusMessage = ErrorMessages.UnAuthorized };
            var answer = await new AuthenticationController(_service).ChangePassword(new ChangePasswordDTO());
            Assert.IsType<UnauthorizedObjectResult>(answer);
        }

        [Fact]
        public void GetMyAccess_IsAGetThatNeedsTheToken()
        {
            var action = Action(nameof(AuthenticationController.GetMyAccess));

            Assert.Null(action.GetCustomAttribute<AllowAnonymousAttribute>());
            Assert.NotNull(action.GetCustomAttribute<HttpGetAttribute>());
            Assert.Equal(ApiActionName.Auth.GetMyAccess, action.GetCustomAttribute<ActionNameAttribute>()?.Name);
        }

        [Fact]
        public async Task GetMyAccess_Success_Answers200AndCallsTheService()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Success, StatusMessage = ErrorMessages.DataRetrievedSuccessfully };

            var answer = await new AuthenticationController(_service).GetMyAccess();

            Assert.Equal(200, Assert.IsType<OkObjectResult>(answer).StatusCode);
            Assert.Equal([nameof(IAuthenticationService.GetMyAccessAsync)], _service.Calls);
        }

        [Fact]
        public async Task GetMyAccess_UserGone_Answers401()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnAuthorized, StatusMessage = ErrorMessages.UnAuthorized };

            var answer = await new AuthenticationController(_service).GetMyAccess();

            Assert.IsType<UnauthorizedObjectResult>(answer);
        }

        [Fact]
        public async Task SwitchRole_Forbidden_Answers403()
        {
            var input = new SwitchRoleDTO { RoleId = 5 };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Forbidden, StatusMessage = AuthMessages.RoleNotAssigned };
            var answer = await new AuthenticationController(_service).SwitchRole(input);
            Assert.Equal(403, Assert.IsType<ObjectResult>(answer).StatusCode);
            Assert.Equal([nameof(IAuthenticationService.SwitchRoleAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }
    }
}
