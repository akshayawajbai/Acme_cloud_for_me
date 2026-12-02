namespace AcMECloud.Auth.Application.Tests.Services.Access
{
    /// <summary>
    /// Tests for <see cref="AccessRightService"/> (phase Admin 02): the caller must be signed in, known and active (401 otherwise); the Admin role
    /// passes every right; another role needs the menu right, the menu code and the right code together (403 otherwise).
    /// </summary>
    public sealed class AccessRightServiceTests
    {
        private const int AdminUserId = 1;
        private const int BusinessAdminUserId = 2;
        private const int BusinessAdminRoleId = 10;
        private const int InactiveUserId = 3;

        private readonly FakeAccessRightRepository _repository = new();

        /// <summary>
        /// Seeds an Admin, a Business Admin and an inactive user.
        /// </summary>
        public AccessRightServiceTests()
        {
            _repository.AddCaller(AdminUserId, AuthenticationLimits.AdminRoleId);
            _repository.AddCaller(BusinessAdminUserId, BusinessAdminRoleId);
            _repository.Callers[InactiveUserId] = new CallerResult { UserId = InactiveUserId, RoleId = BusinessAdminRoleId, Status = 0 };
        }

        /// <summary>
        /// Creates the service for a signed-in user identifier (0 for none).
        /// </summary>
        private AccessRightService CreateService(int signedInUserId)
        {
            return new AccessRightService(_repository, new UserContextData { UserId = signedInUserId, Portal = "Admin" }, NullLogger<AccessRightService>.Instance);
        }

        [Theory]
        [InlineData("HeadOffice")]
        [InlineData("")]
        public async Task CheckSignedInAsync_TokenOfAnotherPortal_Returns403WithoutReadingAdminPortal(string portal)
        {
            _repository.Throws = true;
            var service = new AccessRightService(_repository, new UserContextData { UserId = AdminUserId, RoleId = AuthenticationLimits.AdminRoleId, Portal = portal }, NullLogger<AccessRightService>.Instance);

            var result = await service.CheckRightAsync("User.Users", "Add");

            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, result.StatusMessage);
            Assert.Null(result.ResultData);
        }

        [Fact]
        public async Task CheckSignedInAsync_NoToken_Returns401WithoutReadingTheDatabase()
        {
            _repository.Throws = true;
            var result = await CreateService(0).CheckSignedInAsync();
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(ErrorMessages.UnAuthorized, result.StatusMessage);
        }

        [Theory]
        [InlineData(InactiveUserId)]
        [InlineData(99)]
        public async Task CheckSignedInAsync_InactiveOrUnknownUser_Returns401(int userId)
        {
            var result = await CreateService(userId).CheckSignedInAsync();
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(ErrorMessages.UnAuthorized, result.StatusMessage);
        }

        [Fact]
        public async Task CheckSignedInAsync_ActiveUser_Returns200WithTheCallerReadAfresh()
        {
            var result = await CreateService(BusinessAdminUserId).CheckSignedInAsync();
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(BusinessAdminRoleId, Assert.IsType<CallerResult>(result.ResultData).RoleId);
        }

        [Fact]
        public async Task CheckRightAsync_AdminRole_PassesWithoutARightCheck()
        {
            var result = await CreateService(AdminUserId).CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.View);
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(0, _repository.RightChecks);
        }

        [Fact]
        public async Task CheckRightAsync_RoleWithTheRight_Passes()
        {
            _repository.Grant(BusinessAdminRoleId, RightsCodes.UsersMenu, RightsCodes.View);
            var result = await CreateService(BusinessAdminUserId).CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.View);
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
        }

        [Fact]
        public async Task CheckRightAsync_RoleWithoutTheRight_Returns403()
        {
            _repository.Grant(BusinessAdminRoleId, RightsCodes.UsersMenu, RightsCodes.Add);
            var result = await CreateService(BusinessAdminUserId).CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.View);
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, result.StatusMessage);
            Assert.Null(result.ResultData);
        }

        [Fact]
        public async Task CheckRightAsync_InactiveUser_Returns401WithoutARightCheck()
        {
            var result = await CreateService(InactiveUserId).CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.View);
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(0, _repository.RightChecks);
        }

        [Fact]
        public async Task CheckRightAsync_RepositoryThrows_LetsTheExceptionReachTheCallingService()
        {
            _repository.Throws = true;
            await Assert.ThrowsAsync<InvalidOperationException>(() => CreateService(AdminUserId).CheckRightAsync(RightsCodes.UsersMenu, RightsCodes.View));
        }
    }
}
