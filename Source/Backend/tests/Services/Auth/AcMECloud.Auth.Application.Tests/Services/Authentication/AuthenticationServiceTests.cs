namespace AcMECloud.Auth.Application.Tests.Services.Authentication
{
    /// <summary>
    /// Tests for <see cref="AuthenticationService"/> (phase Admin 01 and phase HeadOffice 01): the legacy portal sign-in (head-office code,
    /// double then single encrypted password), the legacy head-office sign-in on the head office's own database (ADR-020: activated head
    /// offices only, no fallback, branch users refused), the SSO code exchange with the Portal claim (ADR-021), MustChangePassword and rights,
    /// the legacy four-step Forgot Password, Change Password per portal and the role switch; every outcome's StatusCode and StatusMessage, and
    /// the exception paths (500, and 503 when a head-office database does not answer).
    /// </summary>
    public sealed class AuthenticationServiceTests
    {
        private const string AdminUser = "admin";
        private const string AdminPassword = "Admin@123";
        private const string AdminEmail = "admin@example.org";
        private const int AdminRoleUserId = 1;
        private const int BusinessAdminUserId = 2;
        private const int BusinessAdminRoleId = 10;
        private const string HeadOfficeCode = "sdbinm";
        private const string HeadOfficeName = "Salesian Province of Chennai";
        private const string HeadOfficeUser = "sdbinm";
        private const string HeadOfficePassword = "Head@123";
        private const int HeadOfficeUserId = 1;

        private readonly FakeTimeProvider _clock = new();
        private readonly FakeAccessTokenGenerator _tokens = new();
        private readonly FakePasswordCipher _cipher = new();
        private readonly FakeMailService _mail = new();
        private readonly FakeSignInUserSource _source = new();
        private readonly FakeSignInUserSource _headOfficeSource = new();
        private readonly FakeHeadOfficeSignInSourceFactory _headOffices = new();
        private readonly MemorySsoCodeStore _codes = new(new MemoryCache(new MemoryCacheOptions()));
        private readonly MemoryResetCodeStore _resetCodes = new(new MemoryCache(new MemoryCacheOptions()));

        /// <summary>
        /// Seeds the portal users: the Admin (role 1, active, stored single-encrypted) and a Business Admin (role 10).
        /// </summary>
        public AuthenticationServiceTests()
        {
            _source.Users.Add(new FakeSignInUserSource.PortalUser { UserId = AdminRoleUserId, UserName = AdminUser, EncryptedPassword = _cipher.Encrypt(AdminPassword), RoleId = AuthenticationLimits.AdminRoleId, EmailId = AdminEmail });
            _source.Users.Add(new FakeSignInUserSource.PortalUser { UserId = BusinessAdminUserId, UserName = "alex", EncryptedPassword = _cipher.Encrypt("Alex@123"), RoleId = BusinessAdminRoleId, EmailId = "alex@example.org", HeadOfficeCode = "sdbinm", BranchCode = "BR001" });
            _source.Rights.Add(new SessionRightResult { ModuleCode = "User.Users", ActivityCode = "Add" });
            _source.Menu.Add(new SessionMenuEntryResult { FeatureId = 2, Title = "User", Kind = 1, SortOrder = 2, AccessRight = 1 });
            _source.Menu.Add(new SessionMenuEntryResult { FeatureId = 7, ParentId = 2, Title = "User", Kind = 2, RoutePath = "/users", Icon = "Users", SortOrder = 1, AccessRight = 1 });
            _headOfficeSource.Users.Add(new FakeSignInUserSource.PortalUser { UserId = HeadOfficeUserId, UserName = HeadOfficeUser, EncryptedPassword = _cipher.Encrypt(HeadOfficePassword), RoleId = AuthenticationLimits.AdminRoleId, MustChangePassword = true, HeadOfficeCode = HeadOfficeCode });
            _headOfficeSource.Users.Add(new FakeSignInUserSource.PortalUser { UserId = 5, UserName = "branchuser", EncryptedPassword = _cipher.Encrypt(HeadOfficePassword), RoleId = AuthenticationLimits.BranchAdminRoleId, HeadOfficeCode = HeadOfficeCode, BranchCode = "BR001" });
            _headOfficeSource.Users.Add(new FakeSignInUserSource.PortalUser { UserId = 6, UserName = "hoclerk", EncryptedPassword = _cipher.Encrypt(HeadOfficePassword), RoleId = 7, HeadOfficeCode = HeadOfficeCode });
            _headOfficeSource.Menu.Add(new SessionMenuEntryResult { FeatureId = 100, Title = "Home", Kind = 1, RoutePath = "/", SortOrder = 1, AccessRight = 1 });
            _headOffices.Source = _headOfficeSource;
            _headOffices.HeadOffices[HeadOfficeCode] = (HeadOfficeSourceState.Ready, HeadOfficeName);
        }

        /// <summary>
        /// Creates the service over the fakes, with the signed-in user identifier (0 for none) and the given user source.
        /// </summary>
        private AuthenticationService CreateService(int signedInUserId = 0, ISignInUserSource? source = null, int signedInRoleId = 0)
        {
            return new AuthenticationService(source ?? _source, _headOffices, _codes, _resetCodes, _cipher, _mail, _tokens, new UserContextData { UserId = signedInUserId, RoleId = signedInRoleId, Portal = SsoPortals.Admin }, _clock, NullLogger<AuthenticationService>.Instance);
        }

        /// <summary>
        /// Creates the service for a signed-in head-office session (Portal HeadOffice, the head office of the token), or for the given portal.
        /// </summary>
        private AuthenticationService CreateSessionService(int signedInUserId, int signedInRoleId, string portal)
        {
            return new AuthenticationService(_source, _headOffices, _codes, _resetCodes, _cipher, _mail, _tokens, new UserContextData { UserId = signedInUserId, RoleId = signedInRoleId, Portal = portal, HeadOfficeCode = portal == SsoPortals.HeadOffice ? HeadOfficeCode : string.Empty }, _clock, NullLogger<AuthenticationService>.Instance);
        }

        /// <summary>
        /// Signs in successfully and returns the one-time code answer.
        /// </summary>
        private static async Task<SsoSignInResult> SignInAsync(AuthenticationService service, string userName, string password)
        {
            var result = await service.SignInAsync(new SignInDTO { HeadOfficeCode = AuthenticationLimits.PortalHeadOfficeCode, UserName = userName, Password = password });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            return Assert.IsType<SsoSignInResult>(result.ResultData);
        }

        /// <summary>
        /// Reads the 4-digit code out of the last legacy confirmation mail.
        /// </summary>
        private string LastMailedCode()
        {
            string content = _mail.Mails[^1].Content;
            const string Lead = "Confirmation Code to recover your password :";
            return content.Substring(content.IndexOf(Lead, StringComparison.Ordinal) + Lead.Length, AuthenticationLimits.ResetCodeDigits);
        }

        [Fact]
        public async Task SignInAsync_PortalAndRightPassword_ReturnsAdminPortalAndTwoMinuteCode()
        {
            var result = await CreateService().SignInAsync(new SignInDTO { HeadOfficeCode = "portal", UserName = AdminUser, Password = AdminPassword });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AuthMessages.SignedIn, result.StatusMessage);
            var answer = Assert.IsType<SsoSignInResult>(result.ResultData);
            Assert.Equal(SsoPortals.Admin, answer.Portal);
            Assert.Equal(_clock.Now.UtcDateTime.AddSeconds(AuthenticationLimits.SsoCodeLifetimeSeconds), answer.ExpiresAt);
        }

        [Fact]
        public async Task SignInAsync_LegacyOrder_TriesTheDoubleEncryptedPasswordFirst()
        {
            await CreateService().SignInAsync(new SignInDTO { HeadOfficeCode = "portal", UserName = AdminUser, Password = AdminPassword });

            Assert.Equal([_cipher.Encrypt(_cipher.Encrypt(AdminPassword)), _cipher.Encrypt(AdminPassword)], _source.PasswordsTried);
        }

        [Fact]
        public async Task SignInAsync_StoredDoubleEncrypted_SignsIn()
        {
            _source.Users[0].EncryptedPassword = _cipher.Encrypt(_cipher.Encrypt(AdminPassword));

            var result = await CreateService().SignInAsync(new SignInDTO { HeadOfficeCode = "portal", UserName = AdminUser, Password = AdminPassword });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
        }

        [Fact]
        public async Task SignInAsync_PortalInUpperCase_IsLowerCasedAsTheLegacy()
        {
            var result = await CreateService().SignInAsync(new SignInDTO { HeadOfficeCode = "PORTAL", UserName = AdminUser, Password = AdminPassword });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
        }

        [Fact]
        public async Task SignInAsync_HeadOfficeAndRightPassword_ReturnsHeadOfficePortalAndCode()
        {
            var result = await CreateService().SignInAsync(new SignInDTO { HeadOfficeCode = "SDBINM", UserName = HeadOfficeUser, Password = HeadOfficePassword });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AuthMessages.SignedIn, result.StatusMessage);
            var answer = Assert.IsType<SsoSignInResult>(result.ResultData);
            Assert.Equal(SsoPortals.HeadOffice, answer.Portal);
            Assert.Equal([HeadOfficeCode], _headOffices.Asked);
            Assert.Empty(_source.PasswordsTried);
            Assert.Equal([_cipher.Encrypt(_cipher.Encrypt(HeadOfficePassword)), _cipher.Encrypt(HeadOfficePassword)], _headOfficeSource.PasswordsTried);
        }

        [Theory]
        [InlineData(HeadOfficeSourceState.NotFound)]
        [InlineData(HeadOfficeSourceState.NotActivated)]
        public async Task SignInAsync_UnknownOrNotActivatedHeadOffice_ReturnsTheLegacyMessage(HeadOfficeSourceState state)
        {
            _headOffices.HeadOffices[HeadOfficeCode] = (state, HeadOfficeName);

            var result = await CreateService().SignInAsync(new SignInDTO { HeadOfficeCode = HeadOfficeCode, UserName = HeadOfficeUser, Password = HeadOfficePassword });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(AuthMessages.InvalidCredentials, result.StatusMessage);
            Assert.Null(result.ResultData);
            Assert.Empty(_headOfficeSource.PasswordsTried);
        }

        [Fact]
        public async Task SignInAsync_HeadOfficeNotConfigured_ReturnsTheGenericMessageWithoutFallback()
        {
            _headOffices.HeadOffices[HeadOfficeCode] = (HeadOfficeSourceState.NotAvailable, HeadOfficeName);

            var result = await CreateService().SignInAsync(new SignInDTO { HeadOfficeCode = HeadOfficeCode, UserName = AdminUser, Password = AdminPassword });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(AuthMessages.InvalidCredentials, result.StatusMessage);
            Assert.Empty(_source.PasswordsTried);
            Assert.Empty(_headOfficeSource.PasswordsTried);
        }

        [Fact]
        public async Task SignInAsync_HeadOfficeDatabaseDown_ReturnsTheGenericMessage()
        {
            _headOffices.Source = new DbFailingSignInUserSource();

            var result = await CreateService().SignInAsync(new SignInDTO { HeadOfficeCode = HeadOfficeCode, UserName = HeadOfficeUser, Password = HeadOfficePassword });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(AuthMessages.InvalidCredentials, result.StatusMessage);
            Assert.Empty(_source.PasswordsTried);
        }

        [Theory]
        [InlineData(HeadOfficeUser, "Wrong@123")]
        [InlineData(AdminUser, AdminPassword)]
        [InlineData("branchuser", HeadOfficePassword)]
        public async Task SignInAsync_HeadOfficeWrongUserPasswordOrBranchUser_ReturnsTheLegacyMessage(string userName, string password)
        {
            var result = await CreateService().SignInAsync(new SignInDTO { HeadOfficeCode = HeadOfficeCode, UserName = userName, Password = password });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(AuthMessages.InvalidCredentials, result.StatusMessage);
            Assert.Null(result.ResultData);
        }

        [Fact]
        public async Task ExchangeSsoCodeAsync_HeadOfficeCode_IssuesTheHeadOfficeSession()
        {
            var service = CreateService();
            var signIn = Assert.IsType<SsoSignInResult>((await service.SignInAsync(new SignInDTO { HeadOfficeCode = "SDBINM", UserName = HeadOfficeUser, Password = HeadOfficePassword })).ResultData);

            var result = await service.ExchangeSsoCodeAsync(new ExchangeSsoCodeDTO { Code = signIn.Code, Portal = SsoPortals.HeadOffice });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            var session = Assert.IsType<SessionResult>(result.ResultData);
            Assert.Equal(SsoPortals.HeadOffice, session.Portal);
            Assert.Equal(HeadOfficeName, session.User.OrganizationName);
            Assert.Equal(HeadOfficeCode, session.User.OrganizationCode);
            Assert.True(session.AllRights);
            Assert.False(session.MustChangePassword);
            Assert.Equal("Home", Assert.Single(session.Menu).Title);
            Assert.Equal((AuthenticationLimits.AdminRoleId, true), Assert.Single(_headOfficeSource.MenuAsked));
            Assert.Empty(_source.MenuAsked);
            var issued = Assert.Single(_tokens.Users);
            Assert.Equal(SsoPortals.HeadOffice, issued.Portal);
            Assert.Equal(HeadOfficeCode, issued.HeadOfficeCode);
        }

        [Fact]
        public async Task ExchangeSsoCodeAsync_HeadOfficeCodeForTheAdminPortal_IsRefused()
        {
            var service = CreateService();
            var signIn = Assert.IsType<SsoSignInResult>((await service.SignInAsync(new SignInDTO { HeadOfficeCode = HeadOfficeCode, UserName = HeadOfficeUser, Password = HeadOfficePassword })).ResultData);

            var result = await service.ExchangeSsoCodeAsync(new ExchangeSsoCodeDTO { Code = signIn.Code, Portal = SsoPortals.Admin });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(AuthMessages.SsoCodeInvalid, result.StatusMessage);
            Assert.Empty(_tokens.Users);
        }

        [Fact]
        public async Task ExchangeSsoCodeAsync_AdminSession_CarriesTheAdminPortal()
        {
            var service = CreateService();
            var signIn = await SignInAsync(service, AdminUser, AdminPassword);

            var result = await service.ExchangeSsoCodeAsync(new ExchangeSsoCodeDTO { Code = signIn.Code, Portal = SsoPortals.Admin });

            Assert.Equal(SsoPortals.Admin, Assert.IsType<SessionResult>(result.ResultData).Portal);
            Assert.Equal(SsoPortals.Admin, Assert.Single(_tokens.Users).Portal);
            Assert.Empty(_headOffices.Asked);
        }

        [Fact]
        public async Task GetMyAccessAsync_HeadOfficeBranchAdminRole_HasAllRightsOnItsOwnDatabase()
        {
            _headOfficeSource.Users[0].RoleId = AuthenticationLimits.BranchAdminRoleId;

            var result = await CreateSessionService(HeadOfficeUserId, AuthenticationLimits.BranchAdminRoleId, SsoPortals.HeadOffice).GetMyAccessAsync();

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.True(Assert.IsType<SessionAccessResult>(result.ResultData).AllRights);
            Assert.Equal([HeadOfficeCode], _headOffices.Asked);
            Assert.Empty(_source.MenuAsked);
        }

        [Fact]
        public async Task GetMyAccessAsync_HeadOfficeOtherRole_ReadsTheLegacyRights()
        {
            var result = await CreateSessionService(6, 7, SsoPortals.HeadOffice).GetMyAccessAsync();

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.False(Assert.IsType<SessionAccessResult>(result.ResultData).AllRights);
            Assert.Equal((7, false), Assert.Single(_headOfficeSource.MenuAsked));
        }

        [Theory]
        [InlineData("")]
        [InlineData("BranchOffice")]
        public async Task GetMyAccessAsync_TokenWithoutAServedPortal_IsRefused(string portal)
        {
            var result = await CreateSessionService(AdminRoleUserId, AuthenticationLimits.AdminRoleId, portal).GetMyAccessAsync();

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(ErrorMessages.UnAuthorized, result.StatusMessage);
            Assert.Empty(_source.MenuAsked);
            Assert.Empty(_headOfficeSource.MenuAsked);
        }

        [Fact]
        public async Task GetMyAccessAsync_HeadOfficeDeactivatedAfterSignIn_IsRefused()
        {
            _headOffices.HeadOffices[HeadOfficeCode] = (HeadOfficeSourceState.NotActivated, HeadOfficeName);

            var result = await CreateSessionService(HeadOfficeUserId, AuthenticationLimits.AdminRoleId, SsoPortals.HeadOffice).GetMyAccessAsync();

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
        }

        [Fact]
        public async Task ChangePasswordAsync_HeadOfficeSession_ChangesThePasswordInItsOwnDatabase()
        {
            var result = await CreateSessionService(HeadOfficeUserId, AuthenticationLimits.AdminRoleId, SsoPortals.HeadOffice).ChangePasswordAsync(new ChangePasswordDTO { CurrentPassword = HeadOfficePassword, NewPassword = "Chennai@2026", ConfirmPassword = "Chennai@2026" });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AuthMessages.PasswordChanged, result.StatusMessage);
            Assert.Equal(_cipher.Encrypt("Chennai@2026"), _headOfficeSource.Users[0].EncryptedPassword);
            Assert.Equal(_cipher.Encrypt(AdminPassword), _source.Users[0].EncryptedPassword);
        }

        [Fact]
        public async Task SwitchRoleAsync_HeadOfficeSession_KeepsThePortalAndTheOrganization()
        {
            _headOfficeSource.Users[0].RoleId = AuthenticationLimits.BranchAdminRoleId;

            var result = await CreateSessionService(HeadOfficeUserId, AuthenticationLimits.BranchAdminRoleId, SsoPortals.HeadOffice).SwitchRoleAsync(new SwitchRoleDTO { RoleId = AuthenticationLimits.BranchAdminRoleId });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            var session = Assert.IsType<SessionResult>(result.ResultData);
            Assert.Equal(SsoPortals.HeadOffice, session.Portal);
            Assert.Equal(HeadOfficeName, session.User.OrganizationName);
            Assert.Equal(HeadOfficeCode, session.User.OrganizationCode);
            Assert.True(session.AllRights);
            var issued = Assert.Single(_tokens.Users);
            Assert.Equal(SsoPortals.HeadOffice, issued.Portal);
            Assert.Equal(HeadOfficeCode, issued.HeadOfficeCode);
            Assert.Empty(_source.MenuAsked);
        }

        [Theory]
        [InlineData("")]
        [InlineData("BranchOffice")]
        public async Task SwitchRoleAsync_TokenWithoutAServedPortal_IsRefused(string portal)
        {
            var result = await CreateSessionService(AdminRoleUserId, AuthenticationLimits.AdminRoleId, portal).SwitchRoleAsync(new SwitchRoleDTO { RoleId = AuthenticationLimits.AdminRoleId });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Empty(_tokens.Users);
        }

        [Fact]
        public async Task SwitchRoleAsync_HeadOfficeDatabaseDown_ReturnsServiceUnavailable()
        {
            _headOffices.Source = new DbFailingSignInUserSource();

            var result = await CreateSessionService(HeadOfficeUserId, AuthenticationLimits.AdminRoleId, SsoPortals.HeadOffice).SwitchRoleAsync(new SwitchRoleDTO { RoleId = AuthenticationLimits.AdminRoleId });

            Assert.Equal(AuthErrorCodes.ServiceUnavailable, result.StatusCode);
            Assert.Equal(AuthMessages.SignInNotAvailable, result.StatusMessage);
        }

        [Fact]
        public async Task ChangePasswordAsync_HeadOfficeDatabaseDown_ReturnsServiceUnavailable()
        {
            _headOffices.Source = new DbFailingSignInUserSource();

            var result = await CreateSessionService(HeadOfficeUserId, AuthenticationLimits.AdminRoleId, SsoPortals.HeadOffice).ChangePasswordAsync(new ChangePasswordDTO { CurrentPassword = HeadOfficePassword, NewPassword = "Chennai@2026", ConfirmPassword = "Chennai@2026" });

            Assert.Equal(AuthErrorCodes.ServiceUnavailable, result.StatusCode);
            Assert.Equal(AuthMessages.SignInNotAvailable, result.StatusMessage);
        }

        [Theory]
        [InlineData("nohead", AdminUser, AdminPassword)]
        [InlineData("portal", AdminUser, "Wrong@123")]
        [InlineData("portal", "nobody", AdminPassword)]
        [InlineData("portal", "' OR '1'='1", AdminPassword)]
        public async Task SignInAsync_UnknownCodeUserOrWrongPassword_ReturnsTheLegacyMessage(string headOfficeCode, string userName, string password)
        {
            var result = await CreateService().SignInAsync(new SignInDTO { HeadOfficeCode = headOfficeCode, UserName = userName, Password = password });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(AuthMessages.InvalidCredentials, result.StatusMessage);
            Assert.Null(result.ResultData);
        }

        [Fact]
        public async Task SignInAsync_InactiveUser_ReturnsTheLegacyMessage()
        {
            _source.Users[0].Active = false;

            var result = await CreateService().SignInAsync(new SignInDTO { HeadOfficeCode = "portal", UserName = AdminUser, Password = AdminPassword });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(AuthMessages.InvalidCredentials, result.StatusMessage);
        }

        [Fact]
        public async Task SignInAsync_SourceThrows_ReturnsInternalServerError()
        {
            var result = await CreateService(source: new ThrowingSignInUserSource()).SignInAsync(new SignInDTO { HeadOfficeCode = "portal", UserName = AdminUser, Password = AdminPassword });

            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task ExchangeSsoCodeAsync_AdminRole_ReturnsSessionWithAllRights()
        {
            var service = CreateService();
            var signIn = await SignInAsync(service, AdminUser, AdminPassword);

            var result = await service.ExchangeSsoCodeAsync(new ExchangeSsoCodeDTO { Code = signIn.Code, Portal = SsoPortals.Admin });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AuthMessages.SignedIn, result.StatusMessage);
            var session = Assert.IsType<SessionResult>(result.ResultData);
            Assert.Equal(FakeAccessTokenGenerator.TokenText, session.Token);
            Assert.Equal(AdminRoleUserId, session.User.UserId);
            Assert.True(session.AllRights);
            Assert.False(session.MustChangePassword);
            Assert.Equal([2, 7], session.Menu.Select(entry => entry.FeatureId));
            Assert.Equal("/users", session.Menu[1].RoutePath);
            Assert.Equal((AuthenticationLimits.AdminRoleId, true), Assert.Single(_source.MenuAsked));
            Assert.Equal((AuthenticationLimits.AdminRoleId, true), Assert.Single(_source.RightsAsked));
            var right = Assert.Single(session.Rights);
            Assert.Equal("User.Users", right.ModuleCode);
            Assert.Equal("Add", right.ActivityCode);
        }

        [Fact]
        public async Task ExchangeSsoCodeAsync_OtherRole_DoesNotHoldAllRights()
        {
            var service = CreateService();
            var signIn = await SignInAsync(service, "alex", "Alex@123");

            var session = Assert.IsType<SessionResult>((await service.ExchangeSsoCodeAsync(new ExchangeSsoCodeDTO { Code = signIn.Code, Portal = SsoPortals.Admin })).ResultData);

            Assert.False(session.AllRights);
            Assert.Equal(BusinessAdminRoleId, session.User.RoleId);
            Assert.Equal((BusinessAdminRoleId, false), Assert.Single(_source.MenuAsked));
            Assert.Equal((BusinessAdminRoleId, false), Assert.Single(_source.RightsAsked));
        }

        [Fact]
        public async Task ExchangeSsoCodeAsync_Token_CarriesTheHeadOfficeAndBranchCodes()
        {
            var service = CreateService();
            var signIn = await SignInAsync(service, "alex", "Alex@123");

            await service.ExchangeSsoCodeAsync(new ExchangeSsoCodeDTO { Code = signIn.Code, Portal = SsoPortals.Admin });

            var issued = Assert.Single(_tokens.Users);
            Assert.Equal("sdbinm", issued.HeadOfficeCode);
            Assert.Equal("BR001", issued.BranchCode);
        }

        [Fact]
        public async Task SwitchRoleAsync_Token_CarriesTheHeadOfficeAndBranchCodes()
        {
            await CreateService(BusinessAdminUserId).SwitchRoleAsync(new SwitchRoleDTO { RoleId = BusinessAdminRoleId });

            var issued = Assert.Single(_tokens.Users);
            Assert.Equal("sdbinm", issued.HeadOfficeCode);
            Assert.Equal("BR001", issued.BranchCode);
        }

        [Fact]
        public async Task ExchangeSsoCodeAsync_PasswordStatusZero_SaysThePasswordMustBeChanged()
        {
            _source.Users[0].MustChangePassword = true;
            var service = CreateService();
            var signIn = await SignInAsync(service, AdminUser, AdminPassword);

            var session = Assert.IsType<SessionResult>((await service.ExchangeSsoCodeAsync(new ExchangeSsoCodeDTO { Code = signIn.Code, Portal = SsoPortals.Admin })).ResultData);

            Assert.True(session.MustChangePassword);
        }

        [Fact]
        public async Task ExchangeSsoCodeAsync_CodeUsedTwice_RefusesTheSecondTime()
        {
            var service = CreateService();
            var signIn = await SignInAsync(service, AdminUser, AdminPassword);
            await service.ExchangeSsoCodeAsync(new ExchangeSsoCodeDTO { Code = signIn.Code, Portal = SsoPortals.Admin });

            var result = await service.ExchangeSsoCodeAsync(new ExchangeSsoCodeDTO { Code = signIn.Code, Portal = SsoPortals.Admin });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(AuthMessages.SsoCodeInvalid, result.StatusMessage);
        }

        [Fact]
        public async Task ExchangeSsoCodeAsync_OtherPortal_IsRefused()
        {
            var service = CreateService();
            var signIn = await SignInAsync(service, AdminUser, AdminPassword);

            var result = await service.ExchangeSsoCodeAsync(new ExchangeSsoCodeDTO { Code = signIn.Code, Portal = SsoPortals.BranchOffice });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(AuthMessages.SsoCodeInvalid, result.StatusMessage);
        }

        [Fact]
        public async Task ExchangeSsoCodeAsync_ExpiredCode_IsRefused()
        {
            var service = CreateService();
            var signIn = await SignInAsync(service, AdminUser, AdminPassword);
            _clock.Now = _clock.Now.AddSeconds(AuthenticationLimits.SsoCodeLifetimeSeconds + 1);

            var result = await service.ExchangeSsoCodeAsync(new ExchangeSsoCodeDTO { Code = signIn.Code, Portal = SsoPortals.Admin });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
        }

        [Fact]
        public async Task ForgotPasswordAsync_KnownUser_AsksForTheChannel()
        {
            var result = await CreateService().ForgotPasswordAsync(new AccountUserNameDTO { UserName = AdminUser });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AuthMessages.ChooseResetChannel, result.StatusMessage);
        }

        [Fact]
        public async Task ForgotPasswordAsync_UnknownUser_ReturnsTheLegacyMessage()
        {
            var result = await CreateService().ForgotPasswordAsync(new AccountUserNameDTO { UserName = "nobody" });

            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AuthMessages.UserNameIncorrect, result.StatusMessage);
        }

        [Fact]
        public async Task ForgotPasswordAsync_SourceThrows_ReturnsInternalServerError()
        {
            var result = await CreateService(source: new ThrowingSignInUserSource()).ForgotPasswordAsync(new AccountUserNameDTO { UserName = AdminUser });

            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task SendResetCodeAsync_Email_SendsTheLegacyMailWithAFourDigitCode()
        {
            var result = await CreateService().SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AuthMessages.ResetCodeSent, result.StatusMessage);
            var mail = Assert.Single(_mail.Mails);
            Assert.Equal(MailContents.LegacyConfirmationCodeSubject, mail.Subject);
            Assert.Equal(AdminEmail, mail.ToAddress);
            Assert.Matches(AuthenticationLimits.ResetCodePattern, LastMailedCode());
        }

        [Fact]
        public async Task SendResetCodeAsync_Sms_ReturnsSmsNotAvailable()
        {
            var result = await CreateService().SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Sms });

            Assert.Equal(AuthErrorCodes.ServiceUnavailable, result.StatusCode);
            Assert.Equal(AuthMessages.SmsNotAvailable, result.StatusMessage);
            Assert.Empty(_mail.Mails);
        }

        [Fact]
        public async Task SendResetCodeAsync_UnknownUser_ReturnsTheLegacyMessage()
        {
            var result = await CreateService().SendResetCodeAsync(new SendResetCodeDTO { UserName = "nobody", Channel = ResetCodeChannels.Email });

            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AuthMessages.UserNameIncorrect, result.StatusMessage);
        }

        [Fact]
        public async Task SendResetCodeAsync_MailNotSent_ReturnsResetCodeNotSent()
        {
            _mail.Sends = false;

            var result = await CreateService().SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });

            Assert.Equal(AuthErrorCodes.ServiceUnavailable, result.StatusCode);
            Assert.Equal(AuthMessages.ResetCodeNotSent, result.StatusMessage);
        }

        [Fact]
        public async Task SendResetCodeAsync_NoEmailAddress_ReturnsResetCodeNotSentWithoutMailing()
        {
            _source.Users[0].EmailId = null;

            var result = await CreateService().SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });

            Assert.Equal(AuthMessages.ResetCodeNotSent, result.StatusMessage);
            Assert.Empty(_mail.Mails);
        }

        [Fact]
        public async Task VerifyResetCodeAsync_RightCode_IsVerified()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });

            var result = await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = LastMailedCode() });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AuthMessages.ResetCodeVerified, result.StatusMessage);
        }

        [Fact]
        public async Task VerifyResetCodeAsync_WrongCode_ReturnsTheLegacyMessage()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });
            string wrong = LastMailedCode() == "0000" ? "1111" : "0000";

            var result = await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = wrong });

            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AuthMessages.ResetCodeIncorrect, result.StatusMessage);
        }

        [Fact]
        public async Task VerifyResetCodeAsync_NoCodeSent_ReturnsTheLegacyMessage()
        {
            var result = await CreateService().VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = "1234" });

            Assert.Equal(AuthMessages.ResetCodeIncorrect, result.StatusMessage);
        }

        [Fact]
        public async Task VerifyResetCodeAsync_CodeExpired_ReturnsTheLegacyMessage()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });
            _clock.Now = _clock.Now.AddMinutes(AuthenticationLimits.ResetCodeLifetimeMinutes + 1);

            var result = await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = LastMailedCode() });

            Assert.Equal(AuthMessages.ResetCodeIncorrect, result.StatusMessage);
        }

        [Fact]
        public async Task ResetPasswordAsync_VerifiedCode_StoresTheEncryptedPasswordAndForgetsTheCode()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });
            string code = LastMailedCode();
            await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = code });

            var result = await service.ResetPasswordAsync(new ResetPasswordDTO { UserName = AdminUser, Code = code, NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AuthMessages.PasswordChanged, result.StatusMessage);
            Assert.Equal(_cipher.Encrypt("New@2026"), _source.Users[0].EncryptedPassword);
            Assert.Null(_resetCodes.Get(AdminRoleUserId));
        }

        [Fact]
        public async Task ResetPasswordAsync_CodeNotVerified_IsRefusedAndThePasswordStays()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });

            var result = await service.ResetPasswordAsync(new ResetPasswordDTO { UserName = AdminUser, Code = LastMailedCode(), NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AuthMessages.ResetCodeIncorrect, result.StatusMessage);
            Assert.Equal(_cipher.Encrypt(AdminPassword), _source.Users[0].EncryptedPassword);
        }

        [Fact]
        public async Task ResetPasswordAsync_NoCodeSent_IsRefused()
        {
            var result = await CreateService().ResetPasswordAsync(new ResetPasswordDTO { UserName = AdminUser, Code = "1234", NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            Assert.Equal(AuthMessages.ResetCodeIncorrect, result.StatusMessage);
            Assert.Equal(_cipher.Encrypt(AdminPassword), _source.Users[0].EncryptedPassword);
        }

        [Fact]
        public async Task ChangePasswordAsync_NotSignedIn_ReturnsUnAuthorized()
        {
            var result = await CreateService().ChangePasswordAsync(new ChangePasswordDTO { CurrentPassword = AdminPassword, NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(ErrorMessages.UnAuthorized, result.StatusMessage);
        }

        [Fact]
        public async Task ChangePasswordAsync_WrongCurrentPassword_ReturnsTheLegacyMessage()
        {
            var result = await CreateService(AdminRoleUserId).ChangePasswordAsync(new ChangePasswordDTO { CurrentPassword = "Wrong@123", NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AuthMessages.CurrentPasswordIncorrect, result.StatusMessage);
            Assert.Equal(_cipher.Encrypt(AdminPassword), _source.Users[0].EncryptedPassword);
        }

        [Fact]
        public async Task ChangePasswordAsync_RightCurrentPassword_ChangesTheSignedInUsersPassword()
        {
            _source.Users[0].MustChangePassword = true;

            var result = await CreateService(AdminRoleUserId).ChangePasswordAsync(new ChangePasswordDTO { CurrentPassword = AdminPassword, NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AuthMessages.PasswordChanged, result.StatusMessage);
            Assert.Equal(_cipher.Encrypt("New@2026"), _source.Users[0].EncryptedPassword);
            Assert.False(_source.Users[0].MustChangePassword);
        }

        [Fact]
        public async Task ChangePasswordAsync_SourceThrows_ReturnsInternalServerError()
        {
            var result = await CreateService(AdminRoleUserId, new ThrowingSignInUserSource()).ChangePasswordAsync(new ChangePasswordDTO { CurrentPassword = AdminPassword, NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task SwitchRoleAsync_OwnRole_ReturnsASessionWithTheRights()
        {
            var result = await CreateService(BusinessAdminUserId).SwitchRoleAsync(new SwitchRoleDTO { RoleId = BusinessAdminRoleId });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AuthMessages.RoleSwitched, result.StatusMessage);
            var session = Assert.IsType<SessionResult>(result.ResultData);
            Assert.False(session.AllRights);
            Assert.Single(session.Rights);
            Assert.Equal(2, session.Menu.Count);
            Assert.Equal((BusinessAdminRoleId, false), Assert.Single(_source.MenuAsked));
            Assert.Equal((BusinessAdminRoleId, false), Assert.Single(_source.RightsAsked));
        }

        [Fact]
        public async Task SwitchRoleAsync_RoleNotHeld_ReturnsForbidden()
        {
            var result = await CreateService(BusinessAdminUserId).SwitchRoleAsync(new SwitchRoleDTO { RoleId = AuthenticationLimits.AdminRoleId });

            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(AuthMessages.RoleNotAssigned, result.StatusMessage);
        }

        [Fact]
        public async Task SwitchRoleAsync_NotSignedIn_ReturnsUnAuthorized()
        {
            var result = await CreateService().SwitchRoleAsync(new SwitchRoleDTO { RoleId = BusinessAdminRoleId });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
        }

        [Fact]
        public async Task SwitchRoleAsync_SourceThrows_ReturnsInternalServerError()
        {
            var result = await CreateService(BusinessAdminUserId, new ThrowingSignInUserSource()).SwitchRoleAsync(new SwitchRoleDTO { RoleId = BusinessAdminRoleId });

            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task GetMyAccessAsync_OwnRole_ReturnsTheRoleMenuAndRights()
        {
            var result = await CreateService(BusinessAdminUserId, signedInRoleId: BusinessAdminRoleId).GetMyAccessAsync();

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            var access = Assert.IsType<SessionAccessResult>(result.ResultData);
            Assert.False(access.AllRights);
            Assert.Single(access.Rights);
            Assert.Equal(2, access.Menu.Count);
            Assert.Equal((BusinessAdminRoleId, false), Assert.Single(_source.MenuAsked));
            Assert.Equal((BusinessAdminRoleId, false), Assert.Single(_source.RightsAsked));
        }

        [Fact]
        public async Task GetMyAccessAsync_AdminRole_HoldsEveryRight()
        {
            var result = await CreateService(AdminRoleUserId, signedInRoleId: AuthenticationLimits.AdminRoleId).GetMyAccessAsync();

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.True(Assert.IsType<SessionAccessResult>(result.ResultData).AllRights);
            Assert.Equal((AuthenticationLimits.AdminRoleId, true), Assert.Single(_source.MenuAsked));
        }

        [Fact]
        public async Task GetMyAccessAsync_RoleNoLongerHeld_ReturnsUnAuthorized()
        {
            var result = await CreateService(BusinessAdminUserId, signedInRoleId: AuthenticationLimits.AdminRoleId).GetMyAccessAsync();

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Empty(_source.MenuAsked);
        }

        [Fact]
        public async Task GetMyAccessAsync_NotSignedIn_ReturnsUnAuthorized()
        {
            var result = await CreateService().GetMyAccessAsync();

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetMyAccessAsync_SourceThrows_ReturnsInternalServerError()
        {
            var result = await CreateService(BusinessAdminUserId, new ThrowingSignInUserSource(), BusinessAdminRoleId).GetMyAccessAsync();

            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task SendResetCodeAsync_Sms_KeepsNoCodeThatCouldBeGuessed()
        {
            await CreateService().SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Sms });

            Assert.Null(_resetCodes.Get(AdminRoleUserId));
        }

        [Fact]
        public async Task SendResetCodeAsync_MailNotSent_KeepsNoCode()
        {
            _mail.Sends = false;

            await CreateService().SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });

            Assert.Null(_resetCodes.Get(AdminRoleUserId));
        }

        [Fact]
        public async Task SendResetCodeAsync_SmsAfterAnEmail_DoesNotCancelTheMailedCode()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });
            string code = LastMailedCode();

            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Sms });

            Assert.Equal(code, _resetCodes.Get(AdminRoleUserId)?.Code);
        }

        [Fact]
        public async Task VerifyResetCodeAsync_UserNameInAnotherCase_UsesTheSameCodeOfTheUser()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });

            var result = await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = "ADMIN", Code = LastMailedCode() });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
        }

        [Fact]
        public async Task ResetPasswordAsync_SameVerifiedCodeTwice_RefusesTheSecondReset()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });
            string code = LastMailedCode();
            await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = code });
            await service.ResetPasswordAsync(new ResetPasswordDTO { UserName = AdminUser, Code = code, NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            var second = await service.ResetPasswordAsync(new ResetPasswordDTO { UserName = AdminUser, Code = code, NewPassword = "Other@2026", ConfirmPassword = "Other@2026" });

            Assert.Equal(ErrorCodes.UnprocessableEntity, second.StatusCode);
            Assert.Equal(_cipher.Encrypt("New@2026"), _source.Users[0].EncryptedPassword);
        }

        [Fact]
        public async Task ChangePasswordAsync_DeactivatedUserWithAToken_ReturnsUnAuthorized()
        {
            _source.Users[0].Active = false;

            var result = await CreateService(AdminRoleUserId).ChangePasswordAsync(new ChangePasswordDTO { CurrentPassword = AdminPassword, NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(_cipher.Encrypt(AdminPassword), _source.Users[0].EncryptedPassword);
        }

        [Fact]
        public async Task SwitchRoleAsync_DeactivatedUserWithAToken_ReturnsUnAuthorized()
        {
            _source.Users[1].Active = false;

            var result = await CreateService(BusinessAdminUserId).SwitchRoleAsync(new SwitchRoleDTO { RoleId = BusinessAdminRoleId });

            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Null(result.ResultData);
        }

        [Fact]
        public async Task SendResetCodeAsync_SourceThrows_ReturnsInternalServerError()
        {
            var result = await CreateService(source: new ThrowingSignInUserSource()).SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });

            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task VerifyResetCodeAsync_SourceThrows_ReturnsInternalServerError()
        {
            var result = await CreateService(source: new ThrowingSignInUserSource()).VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = "1234" });

            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task ResetPasswordAsync_SourceThrows_ReturnsInternalServerError()
        {
            var result = await CreateService(source: new ThrowingSignInUserSource()).ResetPasswordAsync(new ResetPasswordDTO { UserName = AdminUser, Code = "1234", NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task ResetPasswordAsync_VerifiedButOtherCode_IsRefused()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });
            string code = LastMailedCode();
            await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = code });

            var result = await service.ResetPasswordAsync(new ResetPasswordDTO { UserName = AdminUser, Code = code == "0000" ? "1111" : "0000", NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AuthMessages.ResetCodeIncorrect, result.StatusMessage);
            Assert.Equal(_cipher.Encrypt(AdminPassword), _source.Users[0].EncryptedPassword);
        }

        [Fact]
        public async Task ResetPasswordAsync_VerifiedCodeExpired_IsRefused()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });
            string code = LastMailedCode();
            await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = code });
            _clock.Now = _clock.Now.AddMinutes(AuthenticationLimits.ResetCodeLifetimeMinutes + 1);

            var result = await service.ResetPasswordAsync(new ResetPasswordDTO { UserName = AdminUser, Code = code, NewPassword = "New@2026", ConfirmPassword = "New@2026" });

            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AuthMessages.ResetCodeIncorrect, result.StatusMessage);
        }

        [Fact]
        public async Task VerifyResetCodeAsync_FifthWrongCode_ClearsTheCodeAndAsksForANewOne()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });
            string code = LastMailedCode();
            string wrong = code == "0000" ? "1111" : "0000";
            for (int attempt = 1; attempt < AuthenticationLimits.ResetCodeMaxAttempts; attempt++)
            {
                Assert.Equal(AuthMessages.ResetCodeIncorrect, (await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = wrong })).StatusMessage);
            }

            var last = await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = wrong });
            var afterwards = await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = code });

            Assert.Equal(ErrorCodes.UnprocessableEntity, last.StatusCode);
            Assert.Equal(AuthMessages.ResetCodeAttemptsExceeded, last.StatusMessage);
            Assert.Null(_resetCodes.Get(AdminRoleUserId));
            Assert.Equal(AuthMessages.ResetCodeIncorrect, afterwards.StatusMessage);
        }

        [Fact]
        public async Task VerifyResetCodeAsync_FewerWrongCodesThanTheLimit_StillAcceptsTheRightCode()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });
            string code = LastMailedCode();
            string wrong = code == "0000" ? "1111" : "0000";
            for (int attempt = 1; attempt < AuthenticationLimits.ResetCodeMaxAttempts; attempt++)
            {
                await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = wrong });
            }

            var result = await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = code });

            Assert.Equal(ErrorCodes.Success, result.StatusCode);
        }

        [Fact]
        public async Task ResetPasswordAsync_WrongCodesCountTowardsTheLimit()
        {
            var service = CreateService();
            await service.SendResetCodeAsync(new SendResetCodeDTO { UserName = AdminUser, Channel = ResetCodeChannels.Email });
            string code = LastMailedCode();
            string wrong = code == "0000" ? "1111" : "0000";
            await service.VerifyResetCodeAsync(new VerifyResetCodeDTO { UserName = AdminUser, Code = code });
            ResultArgs last = new();
            for (int attempt = 1; attempt <= AuthenticationLimits.ResetCodeMaxAttempts; attempt++)
            {
                last = await service.ResetPasswordAsync(new ResetPasswordDTO { UserName = AdminUser, Code = wrong, NewPassword = "New@2026", ConfirmPassword = "New@2026" });
            }

            Assert.Equal(AuthMessages.ResetCodeAttemptsExceeded, last.StatusMessage);
            Assert.Null(_resetCodes.Get(AdminRoleUserId));
            Assert.Equal(_cipher.Encrypt(AdminPassword), _source.Users[0].EncryptedPassword);
        }
    }
}
