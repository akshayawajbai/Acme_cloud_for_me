namespace AcMECloud.Auth.API.Tests.Controllers.Profile
{
    /// <summary>
    /// Tests for <see cref="ProfileController"/>: the class needs a token and no action is anonymous; each action has its verb and action name,
    /// calls its service method once and turns the ResultArgs status into the HTTP answer.
    /// </summary>
    public sealed class ProfileControllerTests
    {
        private readonly FakeProfileService _service = new();

        [Fact]
        public void Class_RequiresAToken()
        {
            Assert.NotNull(typeof(ProfileController).GetCustomAttribute<AuthorizeAttribute>());
            Assert.All(typeof(ProfileController).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly), method => Assert.Null(method.GetCustomAttribute<AllowAnonymousAttribute>()));
        }

        [Fact]
        public void Actions_HaveTheirVerbAndName()
        {
            var get = typeof(ProfileController).GetMethod(nameof(ProfileController.GetMyProfile));
            var put = typeof(ProfileController).GetMethod(nameof(ProfileController.UpdateMyProfile));
            Assert.NotNull(get?.GetCustomAttribute<HttpGetAttribute>());
            Assert.Equal(ApiActionName.Auth.GetMyProfile, get?.GetCustomAttribute<ActionNameAttribute>()?.Name);
            Assert.NotNull(put?.GetCustomAttribute<HttpPutAttribute>());
            Assert.Equal(ApiActionName.Auth.UpdateMyProfile, put?.GetCustomAttribute<ActionNameAttribute>()?.Name);
        }

        [Fact]
        public async Task GetMyProfile_Success_Answers200AndCallsTheServiceOnce()
        {
            Assert.IsType<OkObjectResult>(await new ProfileController(_service).GetMyProfile());
            Assert.Equal([nameof(IProfileService.GetMyProfileAsync)], _service.Calls);
        }

        [Fact]
        public async Task GetMyProfile_Unauthorized_Answers401()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnAuthorized, StatusMessage = ErrorMessages.UnAuthorized };
            Assert.IsType<UnauthorizedObjectResult>(await new ProfileController(_service).GetMyProfile());
        }

        [Fact]
        public async Task UpdateMyProfile_Success_Answers200AndPassesTheBody()
        {
            var input = new ProfileDTO { FirstName = "Alex" };
            Assert.IsType<OkObjectResult>(await new ProfileController(_service).UpdateMyProfile(input));
            Assert.Equal([nameof(IProfileService.UpdateMyProfileAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task UpdateMyProfile_ServerError_Answers500()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.InternalServerError, StatusMessage = ErrorMessages.InternalServerError };
            Assert.Equal(500, Assert.IsType<ObjectResult>(await new ProfileController(_service).UpdateMyProfile(new ProfileDTO())).StatusCode);
        }
    }
}
