namespace AcMECloud.Auth.API.Tests.Controllers.Role
{
    /// <summary>
    /// Tests for <see cref="RoleController"/>: the class needs a token and no action is anonymous; each action has its verb and action name,
    /// calls its service method once with the bound DTO and turns the ResultArgs status into the HTTP answer.
    /// </summary>
    public sealed class RoleControllerTests
    {
        private readonly FakeRoleService _service = new();

        /// <summary>
        /// Gets the method of an action by name.
        /// </summary>
        private static MethodInfo Action(string name)
        {
            return typeof(RoleController).GetMethod(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly) ?? throw new InvalidOperationException(name);
        }

        [Fact]
        public void Class_RequiresAToken()
        {
            Assert.NotNull(typeof(RoleController).GetCustomAttribute<AuthorizeAttribute>());
            Assert.All(typeof(RoleController).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly), method => Assert.Null(method.GetCustomAttribute<AllowAnonymousAttribute>()));
        }

        [Theory]
        [InlineData(nameof(RoleController.GetRoles), ApiActionName.Auth.GetRoles, typeof(HttpGetAttribute))]
        [InlineData(nameof(RoleController.GetRoleById), ApiActionName.Auth.GetRoleById, typeof(HttpGetAttribute))]
        [InlineData(nameof(RoleController.SaveRole), ApiActionName.Auth.SaveRole, typeof(HttpPostAttribute))]
        [InlineData(nameof(RoleController.UpdateRole), ApiActionName.Auth.UpdateRole, typeof(HttpPutAttribute))]
        [InlineData(nameof(RoleController.DeleteRole), ApiActionName.Auth.DeleteRole, typeof(HttpDeleteAttribute))]
        public void Actions_HaveTheirVerbAndName(string method, string actionName, Type verb)
        {
            var action = Action(method);
            Assert.NotNull(action.GetCustomAttribute(verb));
            Assert.Equal(actionName, action.GetCustomAttribute<ActionNameAttribute>()?.Name);
        }

        [Fact]
        public async Task GetRoles_Success_Answers200AndCallsTheServiceOnce()
        {
            Assert.IsType<OkObjectResult>(await new RoleController(_service).GetRoles());
            Assert.Equal([nameof(IRoleService.GetRolesAsync)], _service.Calls);
        }

        [Fact]
        public async Task GetRoles_Forbidden_Answers403()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Forbidden, StatusMessage = ErrorMessages.Forbidden };
            Assert.Equal(403, Assert.IsType<ObjectResult>(await new RoleController(_service).GetRoles()).StatusCode);
        }

        [Fact]
        public async Task GetRoleById_NotFound_Answers404AndPassesTheQuery()
        {
            var input = new RoleIdDTO { RoleId = 9 };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.NotFound, StatusMessage = UserManagementMessages.RoleNotFound };
            Assert.IsType<NotFoundObjectResult>(await new RoleController(_service).GetRoleById(input));
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task SaveRole_Created_Answers201AndPassesTheBody()
        {
            var input = new RoleDTO { RoleName = "Auditor" };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Created, StatusMessage = UserManagementMessages.RoleSaved };
            Assert.IsType<CreatedResult>(await new RoleController(_service).SaveRole(input));
            Assert.Equal([nameof(IRoleService.SaveRoleAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task SaveRole_NameUsed_Answers409()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Conflict, StatusMessage = UserManagementMessages.RoleNameExists };
            Assert.IsType<ConflictObjectResult>(await new RoleController(_service).SaveRole(new RoleDTO()));
        }

        [Fact]
        public async Task UpdateRole_Locked_Answers422AndPassesTheBody()
        {
            var input = new RoleUpdateDTO { RoleId = 1, RoleName = "X" };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnprocessableEntity, StatusMessage = UserManagementMessages.RoleLocked };
            Assert.IsType<UnprocessableEntityObjectResult>(await new RoleController(_service).UpdateRole(input));
            Assert.Equal([nameof(IRoleService.UpdateRoleAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task DeleteRole_InUse_Answers409AndPassesTheQuery()
        {
            var input = new RoleIdDTO { RoleId = 11 };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Conflict, StatusMessage = UserManagementMessages.RoleInUse };
            Assert.IsType<ConflictObjectResult>(await new RoleController(_service).DeleteRole(input));
            Assert.Equal([nameof(IRoleService.DeleteRoleAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }
    }
}
