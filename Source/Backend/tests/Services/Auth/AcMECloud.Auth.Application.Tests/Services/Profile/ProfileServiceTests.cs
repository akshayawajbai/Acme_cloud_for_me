namespace AcMECloud.Auth.Application.Tests.Services.Profile
{
    /// <summary>
    /// Tests for <see cref="ProfileService"/> (phase Admin 02): the signed-in, active user reads and updates its own profile (401 otherwise, no
    /// right needed); only the profile fields are answered; every outcome's StatusCode and StatusMessage, and the exception path (500).
    /// </summary>
    public sealed class ProfileServiceTests
    {
        private const int BusinessAdminUserId = 2;
        private const int BusinessAdminRoleId = 10;

        private readonly FakeAccessRightRepository _access = new();
        private readonly FakeUserRepository _users = new();

        /// <summary>
        /// Seeds a Business Admin without any right.
        /// </summary>
        public ProfileServiceTests()
        {
            _access.AddCaller(BusinessAdminUserId, BusinessAdminRoleId);
            _users.Users.Add(new UserDetailResult { UserId = BusinessAdminUserId, UserName = "alex", FirstName = "Alexander", RoleId = BusinessAdminRoleId, Status = 1, EmailId = "alex@example.org", UserRole = "Business Admin", UserStatus = "Active" });
        }

        /// <summary>
        /// Creates the service over the fakes for a signed-in user (0 for none), with the real access check.
        /// </summary>
        private ProfileService CreateService(int signedInUserId = BusinessAdminUserId)
        {
            var userContext = new UserContextData { UserId = signedInUserId, Portal = "Admin" };
            return new ProfileService(_users, new AccessRightService(_access, userContext, NullLogger<AccessRightService>.Instance), userContext, NullLogger<ProfileService>.Instance);
        }

        [Fact]
        public async Task GetMyProfileAsync_SignedIn_Returns200WithOnlyTheProfileFields()
        {
            var result = await CreateService().GetMyProfileAsync();
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(ErrorMessages.DataRetrievedSuccessfully, result.StatusMessage);
            var profile = Assert.IsType<ProfileResult>(result.ResultData);
            Assert.Equal("Alexander", profile.FirstName);
            Assert.Equal("Business Admin", profile.UserRole);
        }

        [Fact]
        public async Task GetMyProfileAsync_NoToken_Returns401()
        {
            var result = await CreateService(0).GetMyProfileAsync();
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(ErrorMessages.UnAuthorized, result.StatusMessage);
        }

        [Fact]
        public async Task GetMyProfileAsync_InactiveUser_Returns401()
        {
            _access.Callers[BusinessAdminUserId].Status = 0;
            var result = await CreateService().GetMyProfileAsync();
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetMyProfileAsync_RepositoryThrows_Returns500()
        {
            _users.Throws = true;
            var result = await CreateService().GetMyProfileAsync();
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task UpdateMyProfileAsync_SignedIn_Returns200AndUpdatesTheOwnRowTrimmed()
        {
            var result = await CreateService().UpdateMyProfileAsync(new ProfileDTO { FirstName = " Alex ", ContactNo = "9876543210", EmailId = "ALEX@Example.org " });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(UserManagementMessages.ProfileUpdated, result.StatusMessage);
            var (userId, input) = Assert.Single(_users.ProfileUpdates);
            Assert.Equal(BusinessAdminUserId, userId);
            Assert.Equal("Alex", input.FirstName);
            Assert.Equal("alex@example.org", input.EmailId);
        }

        [Fact]
        public async Task UpdateMyProfileAsync_NoToken_Returns401WithoutAWrite()
        {
            var result = await CreateService(0).UpdateMyProfileAsync(new ProfileDTO());
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Empty(_users.ProfileUpdates);
        }

        [Fact]
        public async Task UpdateMyProfileAsync_RowGone_Returns401()
        {
            _users.Users.Clear();
            var result = await CreateService().UpdateMyProfileAsync(new ProfileDTO { FirstName = "A", ContactNo = "1", EmailId = "a@b.org" });
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
        }

        [Fact]
        public async Task UpdateMyProfileAsync_RepositoryThrows_Returns500()
        {
            _users.Throws = true;
            var result = await CreateService().UpdateMyProfileAsync(new ProfileDTO { FirstName = "A", ContactNo = "1", EmailId = "a@b.org" });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }
    }
}
