namespace AcMECloud.Auth.Application.Tests.Services.UserRights
{
    /// <summary>
    /// Tests for <see cref="UserRightsService"/> on the dynamic menu (ADR-016, Module > Sub Module > Activity): reading needs User.UserRights/View
    /// and saving User.UserRights/Save on the server (401, 403); the role must be a tree role (422); a saved access level must name an active menu
    /// (422) and a module cannot be Read Only (422); a saved activity must exist (422) and its page must be at Read/Write by the submitted levels,
    /// its module not at Deny (422); the save replaces the role's access levels and activities, saved by the signed-in user; every outcome's
    /// StatusCode and StatusMessage, and the exception path (500).
    /// </summary>
    public sealed class UserRightsServiceTests
    {
        private const int AdminUserId = 1;
        private const int BusinessAdminUserId = 2;
        private const int BusinessAdminRoleId = 10;
        private const int CrmRoleId = 11;
        private const int HomePageId = 1;
        private const int UserModuleId = 2;
        private const int UsersPageId = 7;
        private const int UserRightsPageId = 9;
        private const int UsersAddRightId = 3;
        private const int UserRightsSaveRightId = 13;
        private const int Deny = AcmeMenuCodes.AccessDeny;
        private const int ReadOnly = AcmeMenuCodes.AccessReadOnly;
        private const int ReadWrite = AcmeMenuCodes.AccessReadWrite;

        private readonly FakeAccessRightRepository _access = new();
        private readonly FakeUserRightsRepository _rights = new();

        /// <summary>
        /// Seeds the tree roles (Business Admin, CRM); the top-level page Home; the module User with its pages User (activity Add) and User Rights
        /// (activity Save); and CRM with the module User at Read/Write and the page User at Read Only.
        /// </summary>
        public UserRightsServiceTests()
        {
            _access.AddCaller(AdminUserId, AuthenticationLimits.AdminRoleId);
            _access.AddCaller(BusinessAdminUserId, BusinessAdminRoleId);
            _rights.Roles.Add(new RoleResult { RoleId = BusinessAdminRoleId, RoleName = "Business Admin" });
            _rights.Roles.Add(new RoleResult { RoleId = CrmRoleId, RoleName = "CRM" });
            _rights.Menu.Menus.Add(new MenuNodeResult { MenuId = HomePageId, MenuCode = "Home", Title = "Home", Icon = "House", RoutePath = "/", SortOrder = 1 });
            _rights.Menu.Menus.Add(new MenuNodeResult { MenuId = UserModuleId, MenuCode = "User", Title = "User", Icon = "Users", SortOrder = 2 });
            _rights.Menu.Menus.Add(new MenuNodeResult { MenuId = UsersPageId, ParentMenuId = UserModuleId, MenuCode = RightsCodes.UsersMenu, Title = "User", Icon = "Users", RoutePath = "/users", SortOrder = 1 });
            _rights.Menu.Menus.Add(new MenuNodeResult { MenuId = UserRightsPageId, ParentMenuId = UserModuleId, MenuCode = RightsCodes.UserRightsMenu, Title = "User Rights", Icon = "ListChecks", RoutePath = "/user-rights", SortOrder = 3 });
            _rights.Menu.Rights.Add(new MenuRightResult { MenuRightId = UsersAddRightId, MenuId = UsersPageId, RightCode = RightsCodes.Add, Title = "Add", SortOrder = 1 });
            _rights.Menu.Rights.Add(new MenuRightResult { MenuRightId = UserRightsSaveRightId, MenuId = UserRightsPageId, RightCode = RightsCodes.Save, Title = "Save", SortOrder = 1 });
            _rights.Levels[CrmRoleId] = [new RoleMenuAccessResult { MenuId = UserModuleId, AccessLevel = ReadWrite }, new RoleMenuAccessResult { MenuId = UsersPageId, AccessLevel = ReadOnly }];
        }

        /// <summary>
        /// Creates the service over the fakes for a signed-in user (0 for none), with the real access check.
        /// </summary>
        private UserRightsService CreateService(int signedInUserId = AdminUserId)
        {
            var userContext = new UserContextData { UserId = signedInUserId, Portal = "Admin" };
            return new UserRightsService(_rights, new AccessRightService(_access, userContext, NullLogger<AccessRightService>.Instance), userContext, NullLogger<UserRightsService>.Instance);
        }

        /// <summary>
        /// A save body for CRM with the given access levels (menu identifier, level) and activities.
        /// </summary>
        private static RoleRightsDTO Save(IEnumerable<(int MenuId, int Level)> menus, params int[] menuRightIds)
        {
            return new RoleRightsDTO { RoleId = CrmRoleId, Menus = [.. menus.Select(menu => new RoleMenuAccessDTO { MenuId = menu.MenuId, AccessLevel = menu.Level })], MenuRightIds = [.. menuRightIds] };
        }

        [Fact]
        public async Task GetRightsRolesAsync_Admin_Returns200WithTheRoles()
        {
            var result = await CreateService().GetRightsRolesAsync();
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Same(_rights.Roles, result.ResultData);
        }

        [Fact]
        public async Task GetRightsRolesAsync_RoleWithoutTheViewRight_Returns403()
        {
            _access.Grant(BusinessAdminRoleId, RightsCodes.UserRightsMenu, RightsCodes.Save);
            var result = await CreateService(BusinessAdminUserId).GetRightsRolesAsync();
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, result.StatusMessage);
            Assert.Equal(RightsCodes.UserRightsMenu + "/" + RightsCodes.View, _access.LastCheck);
        }

        [Fact]
        public async Task GetRightsRolesAsync_RepositoryThrows_Returns500()
        {
            _rights.Throws = true;
            var result = await CreateService().GetRightsRolesAsync();
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task GetMenuRightsAsync_RoleWithTheViewRight_Returns200WithTheMenuAndItsActivities()
        {
            _access.Grant(BusinessAdminRoleId, RightsCodes.UserRightsMenu, RightsCodes.View);
            var result = await CreateService(BusinessAdminUserId).GetMenuRightsAsync();
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(ErrorMessages.DataRetrievedSuccessfully, result.StatusMessage);
            var menu = Assert.IsType<MenuRightsResult>(result.ResultData);
            Assert.Equal(4, menu.Menus.Count);
            Assert.Equal(2, menu.Rights.Count);
            Assert.Null(menu.Menus.Single(item => item.MenuId == UserModuleId).RoutePath);
        }

        [Fact]
        public async Task GetMenuRightsAsync_NoToken_Returns401()
        {
            var result = await CreateService(0).GetMenuRightsAsync();
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetMenuRightsAsync_RoleWithoutTheViewRight_Returns403()
        {
            var result = await CreateService(BusinessAdminUserId).GetMenuRightsAsync();
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
        }

        [Fact]
        public async Task GetMenuRightsAsync_RepositoryThrows_Returns500()
        {
            _rights.Throws = true;
            var result = await CreateService().GetMenuRightsAsync();
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task GetRightsByRoleAsync_TreeRole_Returns200WithItsAccessLevelsAndActivities()
        {
            _rights.Held[CrmRoleId] = [UserRightsSaveRightId];
            var result = await CreateService().GetRightsByRoleAsync(new RoleIdDTO { RoleId = CrmRoleId });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            var rights = Assert.IsType<RoleRightsResult>(result.ResultData);
            Assert.Equal([(UserModuleId, ReadWrite), (UsersPageId, ReadOnly)], rights.Menus.Select(menu => (menu.MenuId, menu.AccessLevel)));
            Assert.Equal([UserRightsSaveRightId], rights.MenuRightIds);
        }

        [Fact]
        public async Task GetRightsByRoleAsync_TreeRoleWithoutRights_Returns200WithEmptyLists()
        {
            var result = await CreateService().GetRightsByRoleAsync(new RoleIdDTO { RoleId = BusinessAdminRoleId });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            var rights = Assert.IsType<RoleRightsResult>(result.ResultData);
            Assert.Empty(rights.Menus);
            Assert.Empty(rights.MenuRightIds);
        }

        [Fact]
        public async Task GetRightsByRoleAsync_RoleNotInTheTree_Returns422()
        {
            var result = await CreateService().GetRightsByRoleAsync(new RoleIdDTO { RoleId = AuthenticationLimits.AdminRoleId });
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AuthMessages.RoleIdInvalid, result.StatusMessage);
        }

        [Fact]
        public async Task GetRightsByRoleAsync_RepositoryThrows_Returns500()
        {
            _rights.Throws = true;
            var result = await CreateService().GetRightsByRoleAsync(new RoleIdDTO { RoleId = CrmRoleId });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_PagesAtReadWriteWithActivities_ReplacesTheRoleRightsSavedByTheSignedInUser()
        {
            var input = Save([(HomePageId, ReadOnly), (UserModuleId, ReadWrite), (UsersPageId, ReadWrite), (UserRightsPageId, ReadWrite)], UsersAddRightId, UserRightsSaveRightId);
            var result = await CreateService().SaveRightsByRoleAsync(input);
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(UserManagementMessages.RightsSaved, result.StatusMessage);
            var (saved, createdBy) = Assert.Single(_rights.Saves);
            Assert.Same(input, saved);
            Assert.Equal(AdminUserId, createdBy);
            Assert.Equal([(HomePageId, ReadOnly), (UserModuleId, ReadWrite), (UsersPageId, ReadWrite), (UserRightsPageId, ReadWrite)], _rights.Levels[CrmRoleId].Select(menu => (menu.MenuId, menu.AccessLevel)));
            Assert.Equal([UsersAddRightId, UserRightsSaveRightId], _rights.Held[CrmRoleId]);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_EmptyLists_TakesEveryRightAway()
        {
            var result = await CreateService().SaveRightsByRoleAsync(Save([]));
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Empty(_rights.Levels[CrmRoleId]);
            Assert.Empty(_rights.Held[CrmRoleId]);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_PageAtReadOnlyWithoutActivities_Saves()
        {
            var result = await CreateService().SaveRightsByRoleAsync(Save([(UserModuleId, ReadWrite), (UsersPageId, ReadOnly)]));
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_UnknownMenu_Returns422WithoutASave()
        {
            var result = await CreateService().SaveRightsByRoleAsync(Save([(UserModuleId, ReadWrite), (999, ReadWrite)]));
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(UserManagementMessages.MenuInvalid, result.StatusMessage);
            Assert.Empty(_rights.Saves);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_ModuleAtReadOnly_Returns422WithoutASave()
        {
            var result = await CreateService().SaveRightsByRoleAsync(Save([(UserModuleId, ReadOnly), (UsersPageId, ReadOnly)]));
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(UserManagementMessages.AccessLevelInvalid, result.StatusMessage);
            Assert.Empty(_rights.Saves);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_UnknownActivity_Returns422WithoutASave()
        {
            var result = await CreateService().SaveRightsByRoleAsync(Save([(UserModuleId, ReadWrite), (UsersPageId, ReadWrite)], UsersAddRightId, 999));
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(UserManagementMessages.MenuRightInvalid, result.StatusMessage);
            Assert.Empty(_rights.Saves);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_ActivityOnAReadOnlyPage_Returns422WithoutASave()
        {
            var result = await CreateService().SaveRightsByRoleAsync(Save([(UserModuleId, ReadWrite), (UsersPageId, ReadOnly)], UsersAddRightId));
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(UserManagementMessages.ActivityNeedsReadWrite, result.StatusMessage);
            Assert.Empty(_rights.Saves);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_ActivityOfAPageLeftOut_Returns422WithoutASave()
        {
            var result = await CreateService().SaveRightsByRoleAsync(Save([(UserModuleId, ReadWrite)], UsersAddRightId));
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(UserManagementMessages.ActivityNeedsReadWrite, result.StatusMessage);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_ActivityUnderAModuleAtDeny_Returns422WithoutASave()
        {
            var result = await CreateService().SaveRightsByRoleAsync(Save([(UserModuleId, Deny), (UsersPageId, ReadWrite)], UsersAddRightId));
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(UserManagementMessages.ActivityNeedsReadWrite, result.StatusMessage);
            Assert.Empty(_rights.Saves);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_RoleNotInTheTree_Returns422WithoutASave()
        {
            var input = Save([(UserModuleId, ReadWrite)]);
            input.RoleId = AuthenticationLimits.AdminRoleId;
            var result = await CreateService().SaveRightsByRoleAsync(input);
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AuthMessages.RoleIdInvalid, result.StatusMessage);
            Assert.Empty(_rights.Saves);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_RoleWithOnlyTheViewRight_Returns403WithoutASave()
        {
            _access.Grant(BusinessAdminRoleId, RightsCodes.UserRightsMenu, RightsCodes.View);
            var result = await CreateService(BusinessAdminUserId).SaveRightsByRoleAsync(Save([(UserModuleId, ReadWrite)]));
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(RightsCodes.UserRightsMenu + "/" + RightsCodes.Save, _access.LastCheck);
            Assert.Empty(_rights.Saves);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_RoleWithTheSaveRight_Saves()
        {
            _access.Grant(BusinessAdminRoleId, RightsCodes.UserRightsMenu, RightsCodes.Save);
            var result = await CreateService(BusinessAdminUserId).SaveRightsByRoleAsync(Save([(UserModuleId, ReadWrite), (UsersPageId, ReadWrite)], UsersAddRightId));
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(BusinessAdminUserId, Assert.Single(_rights.Saves).CreatedBy);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_NoToken_Returns401()
        {
            var result = await CreateService(0).SaveRightsByRoleAsync(Save([]));
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Empty(_rights.Saves);
        }

        [Fact]
        public async Task SaveRightsByRoleAsync_RepositoryThrows_Returns500()
        {
            _rights.Throws = true;
            var result = await CreateService().SaveRightsByRoleAsync(Save([]));
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }
    }
}
