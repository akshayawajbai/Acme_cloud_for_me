namespace AcMECloud.Auth.API.Tests.Controllers.User
{
    /// <summary>
    /// Tests for <see cref="UserController"/>: the class needs a token and no action is anonymous; each action has its verb and action name,
    /// calls its service method once with the bound DTO and turns the ResultArgs status into the HTTP answer.
    /// </summary>
    public sealed class UserControllerTests
    {
        private readonly FakeUserService _service = new();

        /// <summary>
        /// Gets the method of an action by name.
        /// </summary>
        private static MethodInfo Action(string name)
        {
            return typeof(UserController).GetMethod(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly) ?? throw new InvalidOperationException(name);
        }

        [Fact]
        public void Class_RequiresAToken()
        {
            Assert.NotNull(typeof(UserController).GetCustomAttribute<AuthorizeAttribute>());
            Assert.All(typeof(UserController).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly), method => Assert.Null(method.GetCustomAttribute<AllowAnonymousAttribute>()));
        }

        [Theory]
        [InlineData(nameof(UserController.GetUsers), ApiActionName.Auth.GetUsers, typeof(HttpGetAttribute))]
        [InlineData(nameof(UserController.GetUserById), ApiActionName.Auth.GetUserById, typeof(HttpGetAttribute))]
        [InlineData(nameof(UserController.CheckUserName), ApiActionName.Auth.CheckUserName, typeof(HttpGetAttribute))]
        [InlineData(nameof(UserController.GetRoleOptions), ApiActionName.Auth.GetRoleOptions, typeof(HttpGetAttribute))]
        [InlineData(nameof(UserController.SaveUser), ApiActionName.Auth.SaveUser, typeof(HttpPostAttribute))]
        [InlineData(nameof(UserController.UpdateUser), ApiActionName.Auth.UpdateUser, typeof(HttpPutAttribute))]
        [InlineData(nameof(UserController.UpdateUserStatus), ApiActionName.Auth.UpdateUserStatus, typeof(HttpPutAttribute))]
        [InlineData(nameof(UserController.ResetUserPassword), ApiActionName.Auth.ResetUserPassword, typeof(HttpPutAttribute))]
        [InlineData(nameof(UserController.DeleteUser), ApiActionName.Auth.DeleteUser, typeof(HttpDeleteAttribute))]
        public void Actions_HaveTheirVerbAndName(string method, string actionName, Type verb)
        {
            var action = Action(method);
            Assert.NotNull(action.GetCustomAttribute(verb));
            Assert.Equal(actionName, action.GetCustomAttribute<ActionNameAttribute>()?.Name);
        }

        [Fact]
        public async Task GetUsers_Success_Answers200AndCallsTheServiceOnce()
        {
            var answer = await new UserController(_service).GetUsers();
            Assert.IsType<OkObjectResult>(answer);
            Assert.Equal([nameof(IUserService.GetUsersAsync)], _service.Calls);
        }

        [Fact]
        public async Task GetUsers_Forbidden_Answers403WithTheEnvelope()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Forbidden, StatusMessage = ErrorMessages.Forbidden };
            var answer = await new UserController(_service).GetUsers();
            var objectResult = Assert.IsType<ObjectResult>(answer);
            Assert.Equal(403, objectResult.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, Assert.IsType<ResultArgs>(objectResult.Value).StatusMessage);
        }

        [Fact]
        public async Task GetUsers_Unauthorized_Answers401()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnAuthorized, StatusMessage = ErrorMessages.UnAuthorized };
            Assert.IsType<UnauthorizedObjectResult>(await new UserController(_service).GetUsers());
        }

        [Fact]
        public async Task GetUserById_NotFound_Answers404AndPassesTheQuery()
        {
            var input = new UserIdDTO { UserId = 9 };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.NotFound, StatusMessage = UserManagementMessages.UserNotFound };
            Assert.IsType<NotFoundObjectResult>(await new UserController(_service).GetUserById(input));
            Assert.Equal([nameof(IUserService.GetUserByIdAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task CheckUserName_Used_Answers409()
        {
            var input = new AccountUserNameDTO { UserName = "alex" };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Conflict, StatusMessage = UserManagementMessages.UserNameExists };
            Assert.IsType<ConflictObjectResult>(await new UserController(_service).CheckUserName(input));
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task GetRoleOptions_Success_Answers200()
        {
            Assert.IsType<OkObjectResult>(await new UserController(_service).GetRoleOptions());
            Assert.Equal([nameof(IUserService.GetRoleOptionsAsync)], _service.Calls);
        }

        [Fact]
        public async Task SaveUser_Created_Answers201AndPassesTheBody()
        {
            var input = new UserAddDTO { UserName = "carl" };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Created, StatusMessage = UserManagementMessages.UserSaved };
            Assert.IsType<CreatedResult>(await new UserController(_service).SaveUser(input));
            Assert.Equal([nameof(IUserService.SaveUserAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task SaveUser_RoleInvalid_Answers422()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnprocessableEntity, StatusMessage = AuthMessages.RoleIdInvalid };
            Assert.IsType<UnprocessableEntityObjectResult>(await new UserController(_service).SaveUser(new UserAddDTO()));
        }

        [Fact]
        public async Task UpdateUser_Success_Answers200AndPassesTheBody()
        {
            var input = new UserUpdateDTO { UserId = 2 };
            Assert.IsType<OkObjectResult>(await new UserController(_service).UpdateUser(input));
            Assert.Equal([nameof(IUserService.UpdateUserAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task UpdateUserStatus_Success_Answers200AndPassesTheBody()
        {
            var input = new UserStatusDTO { UserId = 2, IsActive = true };
            Assert.IsType<OkObjectResult>(await new UserController(_service).UpdateUserStatus(input));
            Assert.Equal([nameof(IUserService.UpdateUserStatusAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task ResetUserPassword_MailNotSent_Answers503()
        {
            var input = new UserIdDTO { UserId = 2 };
            _service.Result = new ResultArgs { StatusCode = AuthErrorCodes.ServiceUnavailable, StatusMessage = UserManagementMessages.PasswordResetMailNotSent };
            Assert.Equal(503, Assert.IsType<ObjectResult>(await new UserController(_service).ResetUserPassword(input)).StatusCode);
            Assert.Equal([nameof(IUserService.ResetUserPasswordAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task DeleteUser_Success_Answers200AndPassesTheQuery()
        {
            var input = new UserIdDTO { UserId = 3 };
            Assert.IsType<OkObjectResult>(await new UserController(_service).DeleteUser(input));
            Assert.Equal([nameof(IUserService.DeleteUserAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task DeleteUser_ServerError_Answers500()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.InternalServerError, StatusMessage = ErrorMessages.InternalServerError };
            Assert.Equal(500, Assert.IsType<ObjectResult>(await new UserController(_service).DeleteUser(new UserIdDTO())).StatusCode);
        }
    }
}
