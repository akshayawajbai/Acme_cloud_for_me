namespace AcMECloud.Administration.Application.Tests.Services.Access
{
    /// <summary>
    /// Tests for <see cref="AccessRightService"/> (phase Admin 07): the caller is the session user (401 without one, no database call); the Admin
    /// role of the session passes every right; another role needs the menu right (403 otherwise).
    /// </summary>
    public sealed class AccessRightServiceTests
    {
        private const int AdminUserId = 1;
        private const int BusinessAdminUserId = 2;
        private const int BusinessAdminRoleId = 10;

        private readonly FakeAccessRightRepository _repository = new();

        /// <summary>
        /// Seeds the sessions of an Admin and a Business Admin.
        /// </summary>
        public AccessRightServiceTests()
        {
            _repository.AddCaller(AdminUserId, TicketLimits.AdminRoleId);
            _repository.AddCaller(BusinessAdminUserId, BusinessAdminRoleId);
        }

        /// <summary>
        /// Creates the service for a signed-in user identifier (0 for none).
        /// </summary>
        private AccessRightService CreateService(int signedInUserId)
        {
            return new AccessRightService(_repository, _repository.Session(signedInUserId), NullLogger<AccessRightService>.Instance);
        }

        [Fact]
        public async Task CheckRightAsync_NoToken_Returns401WithoutReadingTheDatabase()
        {
            _repository.Throws = true;
            var result = await CreateService(0).CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.ViewRight);
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(ErrorMessages.UnAuthorized, result.StatusMessage);
            Assert.Equal(0, _repository.RightChecks);
        }

        [Fact]
        public async Task CheckRightAsync_TokenWithoutSessionUser_Returns401()
        {
            var service = new AccessRightService(_repository, new UserContextData { UserId = BusinessAdminUserId, RoleId = BusinessAdminRoleId, Portal = "Admin" }, NullLogger<AccessRightService>.Instance);
            var result = await service.CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.ViewRight);
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Null(result.ResultData);
        }

        [Theory]
        [InlineData("HeadOffice")]
        [InlineData("")]
        public async Task CheckRightAsync_HeadOfficeRoleOneOrNoPortal_Returns403WithoutARightCheck(string portal)
        {
            var session = _repository.Session(AdminUserId);
            session.Portal = portal;
            var service = new AccessRightService(_repository, session, NullLogger<AccessRightService>.Instance);

            var result = await service.CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.DeleteRight);

            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, result.StatusMessage);
            Assert.Equal(0, _repository.RightChecks);
        }

        [Fact]
        public async Task CheckRightAsync_AdminRole_PassesWithoutARightCheck()
        {
            var result = await CreateService(AdminUserId).CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.DeleteRight);
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AdminUserId, Assert.IsType<UserDetails>(result.ResultData).UserId);
            Assert.Equal(0, _repository.RightChecks);
        }

        [Fact]
        public async Task CheckRightAsync_RoleWithTheRight_PassesWithTheSessionUser()
        {
            _repository.Grant(BusinessAdminRoleId, TicketLimits.ReplyTicketMenu, TicketLimits.ReplyRight);
            var result = await CreateService(BusinessAdminUserId).CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.ReplyRight);
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            var caller = Assert.IsType<UserDetails>(result.ResultData);
            Assert.Equal(BusinessAdminRoleId, caller.RoleId);
            Assert.Equal("portal", caller.HeadOfficeCode);
        }

        [Fact]
        public async Task CheckRightAsync_RoleWithoutTheRight_Returns403()
        {
            _repository.Grant(BusinessAdminRoleId, TicketLimits.ReplyTicketMenu, TicketLimits.ViewRight);
            var result = await CreateService(BusinessAdminUserId).CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.StatusRight);
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, result.StatusMessage);
            Assert.Null(result.ResultData);
        }
    }
}
