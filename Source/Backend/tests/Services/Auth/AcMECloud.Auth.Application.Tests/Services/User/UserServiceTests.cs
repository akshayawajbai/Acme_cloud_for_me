namespace AcMECloud.Auth.Application.Tests.Services.User
{
    /// <summary>
    /// Tests for <see cref="UserService"/> (phase Admin 02): every method checks User/UserView on the server (401, 403), then the legacy rules of
    /// UserView.aspx and UserAdd.aspx: role options, free user name, the Admin user's role kept, reset with the legacy mail, delete refused for
    /// the Admin user and active users; every outcome's StatusCode and StatusMessage, and the exception path (500).
    /// </summary>
    public sealed class UserServiceTests
    {
        private const int AdminUserId = 1;
        private const int BusinessAdminUserId = 2;
        private const int InactiveUserId = 3;
        private const int BusinessAdminRoleId = 10;
        private const int CrmRoleId = 11;

        private readonly FakeAccessRightRepository _access = new();
        private readonly FakeUserRepository _users = new();
        private readonly FakePasswordCipher _cipher = new();
        private readonly FakeMailService _mail = new();

        /// <summary>
        /// Seeds the Admin (user 1, role 1), a Business Admin (user 2, role 10, two e-mail addresses) and an inactive CRM user (user 3), and the
        /// role options Business Admin and CRM.
        /// </summary>
        public UserServiceTests()
        {
            _access.AddCaller(AdminUserId, AuthenticationLimits.AdminRoleId);
            _access.AddCaller(BusinessAdminUserId, BusinessAdminRoleId);
            _users.Users.Add(new UserDetailResult { UserId = AdminUserId, UserName = "admin", RoleId = AuthenticationLimits.AdminRoleId, Status = 1, EmailId = "admin@example.org" });
            _users.Users.Add(new UserDetailResult { UserId = BusinessAdminUserId, UserName = "alex", RoleId = BusinessAdminRoleId, Status = 1, EmailId = "alex@example.org,boss@example.org" });
            _users.Users.Add(new UserDetailResult { UserId = InactiveUserId, UserName = "bob", RoleId = CrmRoleId, Status = 0, EmailId = "bob@example.org" });
            _users.List.Add(new UserListResult { UserId = BusinessAdminUserId, UserName = "alex", IsActive = true, Status = "Active" });
            _users.RoleOptions.Add(new RoleResult { RoleId = BusinessAdminRoleId, RoleName = "Business Admin" });
            _users.RoleOptions.Add(new RoleResult { RoleId = CrmRoleId, RoleName = "CRM" });
        }

        /// <summary>
        /// Creates the service over the fakes for a signed-in user (0 for none), with the real access check.
        /// </summary>
        private UserService CreateService(int signedInUserId = AdminUserId)
        {
            var userContext = new UserContextData { UserId = signedInUserId, Portal = "Admin" };
            return new UserService(_users, new AccessRightService(_access, userContext, NullLogger<AccessRightService>.Instance), _cipher, _mail, userContext, NullLogger<UserService>.Instance);
        }

        /// <summary>
        /// A valid new user form.
        /// </summary>
        private static UserAddDTO NewUser()
        {
            return new UserAddDTO { FirstName = " Carl ", LastName = "Doe", UserName = " carl ", Password = "Carl@1234", ConfirmPassword = "Carl@1234", RoleId = CrmRoleId, ContactNo = "9876543210", EmailId = " Carl@Example.ORG ", CountryCode = "91" };
        }

        [Fact]
        public async Task GetUsersAsync_Admin_Returns200WithTheList()
        {
            var result = await CreateService().GetUsersAsync();
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(ErrorMessages.DataRetrievedSuccessfully, result.StatusMessage);
            Assert.Same(_users.List, result.ResultData);
        }

        [Fact]
        public async Task GetUsersAsync_RoleWithoutUserView_Returns403()
        {
            var result = await CreateService(BusinessAdminUserId).GetUsersAsync();
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, result.StatusMessage);
        }

        [Fact]
        public async Task GetUsersAsync_RoleWithUserView_Returns200()
        {
            _access.Grant(BusinessAdminRoleId, RightsCodes.UsersMenu, RightsCodes.View);
            var result = await CreateService(BusinessAdminUserId).GetUsersAsync();
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
        }

        [Fact]
        public async Task GetUsersAsync_NoToken_Returns401()
        {
            var result = await CreateService(0).GetUsersAsync();
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(ErrorMessages.UnAuthorized, result.StatusMessage);
        }

        [Fact]
        public async Task GetUsersAsync_RepositoryThrows_Returns500()
        {
            _users.Throws = true;
            var result = await CreateService().GetUsersAsync();
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task GetUserByIdAsync_Found_Returns200WithTheUser()
        {
            var result = await CreateService().GetUserByIdAsync(new UserIdDTO { UserId = BusinessAdminUserId });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal("alex", Assert.IsType<UserDetailResult>(result.ResultData).UserName);
        }

        [Fact]
        public async Task GetUserByIdAsync_Unknown_Returns404()
        {
            var result = await CreateService().GetUserByIdAsync(new UserIdDTO { UserId = 99 });
            Assert.Equal(ErrorCodes.NotFound, result.StatusCode);
            Assert.Equal(UserManagementMessages.UserNotFound, result.StatusMessage);
        }

        [Fact]
        public async Task GetUserByIdAsync_RoleWithoutUserView_Returns403()
        {
            var result = await CreateService(BusinessAdminUserId).GetUserByIdAsync(new UserIdDTO { UserId = AdminUserId });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
        }

        [Fact]
        public async Task GetUserByIdAsync_RepositoryThrows_Returns500()
        {
            _access.Throws = true;
            var result = await CreateService().GetUserByIdAsync(new UserIdDTO { UserId = AdminUserId });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task CheckUserNameAsync_Free_Returns200()
        {
            var result = await CreateService().CheckUserNameAsync(new AccountUserNameDTO { UserName = "carl" });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(UserManagementMessages.UserNameAvailable, result.StatusMessage);
        }

        [Fact]
        public async Task CheckUserNameAsync_UsedWithSpacesAndOtherCase_Returns409()
        {
            var result = await CreateService().CheckUserNameAsync(new AccountUserNameDTO { UserName = " ALEX " });
            Assert.Equal(ErrorCodes.Conflict, result.StatusCode);
            Assert.Equal(UserManagementMessages.UserNameExists, result.StatusMessage);
        }

        [Fact]
        public async Task CheckUserNameAsync_RepositoryThrows_Returns500()
        {
            _users.Throws = true;
            var result = await CreateService().CheckUserNameAsync(new AccountUserNameDTO { UserName = "carl" });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task GetRoleOptionsAsync_Caller_ReadsTheOptionsForTheRoleReadAfresh()
        {
            _access.Grant(BusinessAdminRoleId, RightsCodes.UsersMenu, RightsCodes.View);
            var result = await CreateService(BusinessAdminUserId).GetRoleOptionsAsync();
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Same(_users.RoleOptions, result.ResultData);
            Assert.Equal(BusinessAdminRoleId, _users.LastOptionsRoleId);
        }

        [Fact]
        public async Task GetRoleOptionsAsync_RepositoryThrows_Returns500()
        {
            _users.Throws = true;
            var result = await CreateService().GetRoleOptionsAsync();
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task SaveUserAsync_Valid_Returns201AndStoresTheTrimmedFormWithTheEncryptedPassword()
        {
            var result = await CreateService().SaveUserAsync(NewUser());
            Assert.Equal(ErrorCodes.Created, result.StatusCode);
            Assert.Equal(UserManagementMessages.UserSaved, result.StatusMessage);
            var (input, encryptedPassword) = Assert.Single(_users.Added);
            Assert.Equal("carl", input.UserName);
            Assert.Equal("Carl", input.FirstName);
            Assert.Equal("carl@example.org", input.EmailId);
            Assert.Equal(_cipher.Encrypt("Carl@1234"), encryptedPassword);
        }

        [Fact]
        public async Task SaveUserAsync_RoleNotInTheOptions_Returns422()
        {
            var input = NewUser();
            input.RoleId = AuthenticationLimits.AdminRoleId;
            var result = await CreateService().SaveUserAsync(input);
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AuthMessages.RoleIdInvalid, result.StatusMessage);
            Assert.Empty(_users.Added);
        }

        [Fact]
        public async Task SaveUserAsync_UserNameUsed_Returns409()
        {
            var input = NewUser();
            input.UserName = "Alex";
            var result = await CreateService().SaveUserAsync(input);
            Assert.Equal(ErrorCodes.Conflict, result.StatusCode);
            Assert.Equal(UserManagementMessages.UserNameExists, result.StatusMessage);
            Assert.Empty(_users.Added);
        }

        [Fact]
        public async Task SaveUserAsync_RoleWithoutUserView_Returns403AndStoresNothing()
        {
            var result = await CreateService(BusinessAdminUserId).SaveUserAsync(NewUser());
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Empty(_users.Added);
        }

        [Fact]
        public async Task SaveUserAsync_RepositoryThrows_Returns500()
        {
            _users.Throws = true;
            var result = await CreateService().SaveUserAsync(NewUser());
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task UpdateUserAsync_Valid_Returns200AndKeepsTheStoredUserName()
        {
            var input = new UserUpdateDTO { UserId = InactiveUserId, FirstName = "Bob ", RoleId = BusinessAdminRoleId, ContactNo = "9876543210", EmailId = "BOB@example.org" };
            var result = await CreateService().UpdateUserAsync(input);
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(UserManagementMessages.UserSaved, result.StatusMessage);
            var (stored, userName) = Assert.Single(_users.Updated);
            Assert.Equal("bob", userName);
            Assert.Equal("Bob", stored.FirstName);
            Assert.Equal("bob@example.org", stored.EmailId);
            Assert.Equal(BusinessAdminRoleId, stored.RoleId);
        }

        [Fact]
        public async Task UpdateUserAsync_AdminUser_KeepsItsRole()
        {
            var input = new UserUpdateDTO { UserId = AdminUserId, FirstName = "Admin", RoleId = CrmRoleId, ContactNo = "9876543210", EmailId = "admin@example.org" };
            var result = await CreateService().UpdateUserAsync(input);
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AuthenticationLimits.AdminRoleId, Assert.Single(_users.Updated).Input.RoleId);
        }

        [Fact]
        public async Task UpdateUserAsync_Unknown_Returns404()
        {
            var result = await CreateService().UpdateUserAsync(new UserUpdateDTO { UserId = 99, RoleId = CrmRoleId });
            Assert.Equal(ErrorCodes.NotFound, result.StatusCode);
            Assert.Equal(UserManagementMessages.UserNotFound, result.StatusMessage);
        }

        [Fact]
        public async Task UpdateUserAsync_RoleNotInTheOptions_Returns422()
        {
            var result = await CreateService().UpdateUserAsync(new UserUpdateDTO { UserId = InactiveUserId, RoleId = AuthenticationLimits.AdminRoleId });
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AuthMessages.RoleIdInvalid, result.StatusMessage);
            Assert.Empty(_users.Updated);
        }

        [Fact]
        public async Task UpdateUserAsync_RoleWithoutUserView_Returns403()
        {
            var result = await CreateService(BusinessAdminUserId).UpdateUserAsync(new UserUpdateDTO { UserId = InactiveUserId, RoleId = CrmRoleId });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
        }

        [Fact]
        public async Task UpdateUserAsync_RepositoryThrows_Returns500()
        {
            _users.Throws = true;
            var result = await CreateService().UpdateUserAsync(new UserUpdateDTO { UserId = InactiveUserId, RoleId = CrmRoleId });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Theory]
        [InlineData(true, 1, UserManagementMessages.UserActivated)]
        [InlineData(false, 0, UserManagementMessages.UserDeactivated)]
        public async Task UpdateUserStatusAsync_Status_Returns200WithTheLegacyMessage(bool isActive, int status, string message)
        {
            var result = await CreateService().UpdateUserStatusAsync(new UserStatusDTO { UserId = BusinessAdminUserId, IsActive = isActive });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(message, result.StatusMessage);
            Assert.Equal((BusinessAdminUserId, status), Assert.Single(_users.StatusChanges));
        }

        [Fact]
        public async Task UpdateUserStatusAsync_Unknown_Returns404()
        {
            var result = await CreateService().UpdateUserStatusAsync(new UserStatusDTO { UserId = 99 });
            Assert.Equal(ErrorCodes.NotFound, result.StatusCode);
            Assert.Empty(_users.StatusChanges);
        }

        [Fact]
        public async Task UpdateUserStatusAsync_RoleWithoutUserView_Returns403()
        {
            var result = await CreateService(BusinessAdminUserId).UpdateUserStatusAsync(new UserStatusDTO { UserId = InactiveUserId, IsActive = true });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
        }

        [Fact]
        public async Task UpdateUserStatusAsync_RepositoryThrows_Returns500()
        {
            _users.Throws = true;
            var result = await CreateService().UpdateUserStatusAsync(new UserStatusDTO { UserId = BusinessAdminUserId });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task ResetUserPasswordAsync_Known_StoresTheEncryptedRandomPasswordAndMailsIt()
        {
            var result = await CreateService().ResetUserPasswordAsync(new UserIdDTO { UserId = BusinessAdminUserId });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(UserManagementMessages.PasswordReset, result.StatusMessage);
            Assert.Null(result.ResultData);
            var (userId, encryptedPassword) = Assert.Single(_users.Resets);
            Assert.Equal(BusinessAdminUserId, userId);
            var mail = Assert.Single(_mail.Mails);
            Assert.Equal(MailContents.LegacyPasswordResetSubject, mail.Subject);
            Assert.Equal("alex@example.org", mail.ToAddress);
            Assert.Equal("boss@example.org", mail.CcAddress);
            string password = encryptedPassword["enc(".Length..^1];
            Assert.Equal(LegacyRandomPassword.Length, password.Length);
            Assert.Equal(MailContents.LegacyPasswordReset("alex", password), mail.Content);
        }

        [Fact]
        public async Task ResetUserPasswordAsync_MailNotSent_Returns503AndThePasswordStaysReset()
        {
            _mail.Sends = false;
            var result = await CreateService().ResetUserPasswordAsync(new UserIdDTO { UserId = BusinessAdminUserId });
            Assert.Equal(AuthErrorCodes.ServiceUnavailable, result.StatusCode);
            Assert.Equal(UserManagementMessages.PasswordResetMailNotSent, result.StatusMessage);
            Assert.Single(_users.Resets);
        }

        [Fact]
        public async Task ResetUserPasswordAsync_Unknown_Returns404WithoutAMail()
        {
            var result = await CreateService().ResetUserPasswordAsync(new UserIdDTO { UserId = 99 });
            Assert.Equal(ErrorCodes.NotFound, result.StatusCode);
            Assert.Empty(_users.Resets);
            Assert.Empty(_mail.Mails);
        }

        [Fact]
        public async Task ResetUserPasswordAsync_RoleWithoutUserView_Returns403()
        {
            var result = await CreateService(BusinessAdminUserId).ResetUserPasswordAsync(new UserIdDTO { UserId = AdminUserId });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Empty(_users.Resets);
        }

        [Fact]
        public async Task ResetUserPasswordAsync_RepositoryThrows_Returns500()
        {
            _users.Throws = true;
            var result = await CreateService().ResetUserPasswordAsync(new UserIdDTO { UserId = BusinessAdminUserId });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task DeleteUserAsync_AdminUser_Returns422()
        {
            var result = await CreateService().DeleteUserAsync(new UserIdDTO { UserId = AdminUserId });
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(UserManagementMessages.AdminUserDelete, result.StatusMessage);
            Assert.Empty(_users.Deleted);
        }

        [Fact]
        public async Task DeleteUserAsync_ActiveUser_Returns422()
        {
            var result = await CreateService().DeleteUserAsync(new UserIdDTO { UserId = BusinessAdminUserId });
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(UserManagementMessages.ActiveUserDelete, result.StatusMessage);
            Assert.Empty(_users.Deleted);
        }

        [Fact]
        public async Task DeleteUserAsync_InactiveUser_Returns200()
        {
            var result = await CreateService().DeleteUserAsync(new UserIdDTO { UserId = InactiveUserId });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(UserManagementMessages.UserDeleted, result.StatusMessage);
            Assert.Equal([InactiveUserId], _users.Deleted);
        }

        [Fact]
        public async Task DeleteUserAsync_Unknown_Returns404()
        {
            var result = await CreateService().DeleteUserAsync(new UserIdDTO { UserId = 99 });
            Assert.Equal(ErrorCodes.NotFound, result.StatusCode);
            Assert.Equal(UserManagementMessages.UserNotFound, result.StatusMessage);
        }

        [Fact]
        public async Task DeleteUserAsync_RoleWithoutUserView_Returns403()
        {
            var result = await CreateService(BusinessAdminUserId).DeleteUserAsync(new UserIdDTO { UserId = InactiveUserId });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Empty(_users.Deleted);
        }

        [Fact]
        public async Task DeleteUserAsync_RepositoryThrows_Returns500()
        {
            _users.Throws = true;
            var result = await CreateService().DeleteUserAsync(new UserIdDTO { UserId = InactiveUserId });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Theory]
        [InlineData("GetUsers", RightsCodes.View)]
        [InlineData("GetUserById", RightsCodes.View)]
        [InlineData("CheckUserName", RightsCodes.View)]
        [InlineData("GetRoleOptions", RightsCodes.View)]
        [InlineData("SaveUser", RightsCodes.Add)]
        [InlineData("UpdateUser", RightsCodes.Edit)]
        [InlineData("UpdateUserStatus", RightsCodes.Status)]
        [InlineData("ResetUserPassword", RightsCodes.ResetPassword)]
        [InlineData("DeleteUser", RightsCodes.Delete)]
        public async Task Action_RoleWithoutTheActionRight_Returns403ForThatRightOfTheUserPage(string action, string rightCode)
        {
            // The role holds another right of the page, never the one the action needs (View for a write, Add for a read).
            _access.Grant(BusinessAdminRoleId, RightsCodes.UsersMenu, rightCode == RightsCodes.View ? RightsCodes.Add : RightsCodes.View);
            var service = CreateService(BusinessAdminUserId);
            var result = action switch
            {
                "GetUsers" => await service.GetUsersAsync(),
                "GetUserById" => await service.GetUserByIdAsync(new UserIdDTO { UserId = InactiveUserId }),
                "CheckUserName" => await service.CheckUserNameAsync(new AccountUserNameDTO { UserName = "carl" }),
                "GetRoleOptions" => await service.GetRoleOptionsAsync(),
                "SaveUser" => await service.SaveUserAsync(NewUser()),
                "UpdateUser" => await service.UpdateUserAsync(new UserUpdateDTO { UserId = InactiveUserId }),
                "UpdateUserStatus" => await service.UpdateUserStatusAsync(new UserStatusDTO { UserId = InactiveUserId, IsActive = true }),
                "ResetUserPassword" => await service.ResetUserPasswordAsync(new UserIdDTO { UserId = InactiveUserId }),
                _ => await service.DeleteUserAsync(new UserIdDTO { UserId = InactiveUserId }),
            };
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(RightsCodes.UsersMenu + "/" + rightCode, _access.LastCheck);
        }

        [Fact]
        public async Task SaveUserAsync_RoleWithTheAddRight_PassesTheRightCheck()
        {
            _access.Grant(BusinessAdminRoleId, RightsCodes.UsersMenu, RightsCodes.Add);
            var result = await CreateService(BusinessAdminUserId).SaveUserAsync(NewUser());
            Assert.NotEqual(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(RightsCodes.UsersMenu + "/" + RightsCodes.Add, _access.LastCheck);
        }
    }
}
