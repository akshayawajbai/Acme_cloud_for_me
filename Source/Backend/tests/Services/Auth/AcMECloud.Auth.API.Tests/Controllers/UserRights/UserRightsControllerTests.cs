namespace AcMECloud.Auth.API.Tests.Controllers.UserRights
{
    /// <summary>
    /// Tests for <see cref="UserRightsController"/>: the class needs a token and no action is anonymous; each action has its verb and action
    /// name, calls its service method once with the bound DTO and turns the ResultArgs status into the HTTP answer.
    /// </summary>
    public sealed class UserRightsControllerTests
    {
        private readonly FakeUserRightsService _service = new();

        /// <summary>
        /// Gets the method of an action by name.
        /// </summary>
        private static MethodInfo Action(string name)
        {
            return typeof(UserRightsController).GetMethod(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly) ?? throw new InvalidOperationException(name);
        }

        [Fact]
        public void Class_RequiresAToken()
        {
            Assert.NotNull(typeof(UserRightsController).GetCustomAttribute<AuthorizeAttribute>());
            Assert.All(typeof(UserRightsController).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly), method => Assert.Null(method.GetCustomAttribute<AllowAnonymousAttribute>()));
        }

        [Theory]
        [InlineData(nameof(UserRightsController.GetRightsRoles), ApiActionName.Auth.GetRightsRoles, typeof(HttpGetAttribute))]
        [InlineData(nameof(UserRightsController.GetMenuRights), ApiActionName.Auth.GetMenuRights, typeof(HttpGetAttribute))]
        [InlineData(nameof(UserRightsController.GetRightsByRole), ApiActionName.Auth.GetRightsByRole, typeof(HttpGetAttribute))]
        [InlineData(nameof(UserRightsController.SaveRightsByRole), ApiActionName.Auth.SaveRightsByRole, typeof(HttpPutAttribute))]
        public void Actions_HaveTheirVerbAndName(string method, string actionName, Type verb)
        {
            var action = Action(method);
            Assert.NotNull(action.GetCustomAttribute(verb));
            Assert.Equal(actionName, action.GetCustomAttribute<ActionNameAttribute>()?.Name);
        }

        [Fact]
        public async Task GetRightsRoles_Success_Answers200AndCallsTheServiceOnce()
        {
            Assert.IsType<OkObjectResult>(await new UserRightsController(_service).GetRightsRoles());
            Assert.Equal([nameof(IUserRightsService.GetRightsRolesAsync)], _service.Calls);
        }

        [Fact]
        public async Task GetMenuRights_Forbidden_Answers403()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Forbidden, StatusMessage = ErrorMessages.Forbidden };
            Assert.Equal(403, Assert.IsType<ObjectResult>(await new UserRightsController(_service).GetMenuRights()).StatusCode);
            Assert.Equal([nameof(IUserRightsService.GetMenuRightsAsync)], _service.Calls);
        }

        [Fact]
        public async Task GetRightsByRole_RoleInvalid_Answers422AndPassesTheQuery()
        {
            var input = new RoleIdDTO { RoleId = 1 };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnprocessableEntity, StatusMessage = AuthMessages.RoleIdInvalid };
            Assert.IsType<UnprocessableEntityObjectResult>(await new UserRightsController(_service).GetRightsByRole(input));
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task SaveRightsByRole_Success_Answers200AndPassesTheBody()
        {
            var input = new RoleRightsDTO { RoleId = 11, Menus = [new RoleMenuAccessDTO { MenuId = 2, AccessLevel = AcmeMenuCodes.AccessReadWrite }, new RoleMenuAccessDTO { MenuId = 7, AccessLevel = AcmeMenuCodes.AccessReadWrite }], MenuRightIds = [3] };
            Assert.IsType<OkObjectResult>(await new UserRightsController(_service).SaveRightsByRole(input));
            Assert.Equal([nameof(IUserRightsService.SaveRightsByRoleAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }
    }
}
