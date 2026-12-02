namespace AcMECloud.Auth.Application.Tests.Services.Role
{
    /// <summary>
    /// Tests for <see cref="RoleService"/> (phase Admin 02): every method checks User/UserRoleView on the server (401, 403); locked roles (Admin,
    /// Branch Admin); duplicate names refused before the write and by the unique key; a role in use refused by the database (409); every
    /// outcome's StatusCode and StatusMessage, and the exception path (500).
    /// </summary>
    public sealed class RoleServiceTests
    {
        private const int AdminUserId = 1;
        private const int BusinessAdminUserId = 2;
        private const int BusinessAdminRoleId = 10;
        private const int CrmRoleId = 11;
        private const int BranchAdminRoleId = 2;

        private readonly FakeAccessRightRepository _access = new();
        private readonly FakeRoleRepository _roles = new();

        /// <summary>
        /// Seeds the portal roles Business Admin, CRM and Branch Admin, and the Admin role (not in the portal list).
        /// </summary>
        public RoleServiceTests()
        {
            _access.AddCaller(AdminUserId, AuthenticationLimits.AdminRoleId);
            _access.AddCaller(BusinessAdminUserId, BusinessAdminRoleId);
            _roles.Roles.Add(new RoleListResult { RoleId = BranchAdminRoleId, RoleName = "Branch Admin" });
            _roles.Roles.Add(new RoleListResult { RoleId = BusinessAdminRoleId, RoleName = "Business Admin" });
            _roles.Roles.Add(new RoleListResult { RoleId = CrmRoleId, RoleName = "CRM" });
            _roles.OtherRoles.Add(new RoleListResult { RoleId = AuthenticationLimits.AdminRoleId, RoleName = "Admin" });
        }

        /// <summary>
        /// Creates the service over the fakes for a signed-in user (0 for none), with the real access check.
        /// </summary>
        private RoleService CreateService(int signedInUserId = AdminUserId)
        {
            var userContext = new UserContextData { UserId = signedInUserId, Portal = "Admin" };
            return new RoleService(_roles, new AccessRightService(_access, userContext, NullLogger<AccessRightService>.Instance), userContext, NullLogger<RoleService>.Instance);
        }

        [Fact]
        public async Task GetRolesAsync_Admin_Returns200WithTheLockedFlags()
        {
            var result = await CreateService().GetRolesAsync();
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            var roles = Assert.IsType<List<RoleListResult>>(result.ResultData);
            Assert.True(roles.Single(role => role.RoleId == BranchAdminRoleId).IsLocked);
            Assert.False(roles.Single(role => role.RoleId == CrmRoleId).IsLocked);
        }

        [Fact]
        public async Task GetRolesAsync_RoleWithoutUserRoleView_Returns403()
        {
            _access.Grant(BusinessAdminRoleId, RightsCodes.UsersMenu, RightsCodes.View);
            var result = await CreateService(BusinessAdminUserId).GetRolesAsync();
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, result.StatusMessage);
        }

        [Fact]
        public async Task GetRolesAsync_NoToken_Returns401()
        {
            var result = await CreateService(0).GetRolesAsync();
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetRolesAsync_RepositoryThrows_Returns500()
        {
            _roles.Throws = true;
            var result = await CreateService().GetRolesAsync();
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task GetRoleByIdAsync_AdminRole_Returns200Locked()
        {
            var result = await CreateService().GetRoleByIdAsync(new RoleIdDTO { RoleId = AuthenticationLimits.AdminRoleId });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.True(Assert.IsType<RoleListResult>(result.ResultData).IsLocked);
        }

        [Fact]
        public async Task GetRoleByIdAsync_Unknown_Returns404()
        {
            var result = await CreateService().GetRoleByIdAsync(new RoleIdDTO { RoleId = 99 });
            Assert.Equal(ErrorCodes.NotFound, result.StatusCode);
            Assert.Equal(UserManagementMessages.RoleNotFound, result.StatusMessage);
        }

        [Fact]
        public async Task GetRoleByIdAsync_RepositoryThrows_Returns500()
        {
            _roles.Throws = true;
            var result = await CreateService().GetRoleByIdAsync(new RoleIdDTO { RoleId = CrmRoleId });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task SaveRoleAsync_NewName_Returns201WithTheTrimmedName()
        {
            var result = await CreateService().SaveRoleAsync(new RoleDTO { RoleName = " Auditor " });
            Assert.Equal(ErrorCodes.Created, result.StatusCode);
            Assert.Equal(UserManagementMessages.RoleSaved, result.StatusMessage);
            Assert.Equal(["Add:Auditor"], _roles.Writes);
        }

        [Fact]
        public async Task SaveRoleAsync_NameInTheListOtherCase_Returns409WithoutAWrite()
        {
            var result = await CreateService().SaveRoleAsync(new RoleDTO { RoleName = "crm" });
            Assert.Equal(ErrorCodes.Conflict, result.StatusCode);
            Assert.Equal(UserManagementMessages.RoleNameExists, result.StatusMessage);
            Assert.Empty(_roles.Writes);
        }

        [Fact]
        public async Task SaveRoleAsync_UniqueKeyRefuses_Returns409()
        {
            _roles.WriteException = MySqlExceptions.Create(MySqlErrorCode.DuplicateKeyEntry);
            var result = await CreateService().SaveRoleAsync(new RoleDTO { RoleName = "Admin" });
            Assert.Equal(ErrorCodes.Conflict, result.StatusCode);
            Assert.Equal(UserManagementMessages.RoleNameExists, result.StatusMessage);
        }

        [Fact]
        public async Task SaveRoleAsync_RoleWithoutUserRoleView_Returns403()
        {
            var result = await CreateService(BusinessAdminUserId).SaveRoleAsync(new RoleDTO { RoleName = "Auditor" });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Empty(_roles.Writes);
        }

        [Fact]
        public async Task SaveRoleAsync_RepositoryThrows_Returns500()
        {
            _roles.WriteException = new InvalidOperationException("database down");
            var result = await CreateService().SaveRoleAsync(new RoleDTO { RoleName = "Auditor" });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task UpdateRoleAsync_NewName_Returns200()
        {
            var result = await CreateService().UpdateRoleAsync(new RoleUpdateDTO { RoleId = CrmRoleId, RoleName = "Customer Care " });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(UserManagementMessages.RoleSaved, result.StatusMessage);
            Assert.Equal(["Update:11:Customer Care"], _roles.Writes);
        }

        [Fact]
        public async Task UpdateRoleAsync_SameNameOtherCase_Returns200()
        {
            var result = await CreateService().UpdateRoleAsync(new RoleUpdateDTO { RoleId = CrmRoleId, RoleName = "Crm" });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
        }

        [Fact]
        public async Task UpdateRoleAsync_AnotherRolesName_Returns409()
        {
            var result = await CreateService().UpdateRoleAsync(new RoleUpdateDTO { RoleId = CrmRoleId, RoleName = "Business Admin" });
            Assert.Equal(ErrorCodes.Conflict, result.StatusCode);
            Assert.Equal(UserManagementMessages.RoleNameExists, result.StatusMessage);
            Assert.Empty(_roles.Writes);
        }

        [Theory]
        [InlineData(BranchAdminRoleId)]
        [InlineData(AuthenticationLimits.AdminRoleId)]
        public async Task UpdateRoleAsync_LockedRole_Returns422(int roleId)
        {
            var result = await CreateService().UpdateRoleAsync(new RoleUpdateDTO { RoleId = roleId, RoleName = "Renamed" });
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(UserManagementMessages.RoleLocked, result.StatusMessage);
            Assert.Empty(_roles.Writes);
        }

        [Fact]
        public async Task UpdateRoleAsync_Unknown_Returns404()
        {
            var result = await CreateService().UpdateRoleAsync(new RoleUpdateDTO { RoleId = 99, RoleName = "X" });
            Assert.Equal(ErrorCodes.NotFound, result.StatusCode);
        }

        [Fact]
        public async Task UpdateRoleAsync_UniqueKeyRefuses_Returns409()
        {
            _roles.WriteException = MySqlExceptions.Create(MySqlErrorCode.DuplicateKeyEntry);
            var result = await CreateService().UpdateRoleAsync(new RoleUpdateDTO { RoleId = CrmRoleId, RoleName = "Admin" });
            Assert.Equal(ErrorCodes.Conflict, result.StatusCode);
        }

        [Fact]
        public async Task UpdateRoleAsync_RoleWithoutUserRoleView_Returns403()
        {
            var result = await CreateService(BusinessAdminUserId).UpdateRoleAsync(new RoleUpdateDTO { RoleId = CrmRoleId, RoleName = "X" });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
        }

        [Fact]
        public async Task UpdateRoleAsync_RepositoryThrows_Returns500()
        {
            _roles.Throws = true;
            var result = await CreateService().UpdateRoleAsync(new RoleUpdateDTO { RoleId = CrmRoleId, RoleName = "X" });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Fact]
        public async Task DeleteRoleAsync_Unused_Returns200()
        {
            var result = await CreateService().DeleteRoleAsync(new RoleIdDTO { RoleId = CrmRoleId });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(UserManagementMessages.RoleDeleted, result.StatusMessage);
            Assert.Equal(["Delete:11"], _roles.Writes);
        }

        [Fact]
        public async Task DeleteRoleAsync_UsedByUsersOrRights_Returns409()
        {
            _roles.WriteException = MySqlExceptions.Create(MySqlErrorCode.RowIsReferenced2);
            var result = await CreateService().DeleteRoleAsync(new RoleIdDTO { RoleId = CrmRoleId });
            Assert.Equal(ErrorCodes.Conflict, result.StatusCode);
            Assert.Equal(UserManagementMessages.RoleInUse, result.StatusMessage);
        }

        [Theory]
        [InlineData(BranchAdminRoleId)]
        [InlineData(AuthenticationLimits.AdminRoleId)]
        public async Task DeleteRoleAsync_LockedRole_Returns422(int roleId)
        {
            var result = await CreateService().DeleteRoleAsync(new RoleIdDTO { RoleId = roleId });
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(UserManagementMessages.RoleLocked, result.StatusMessage);
            Assert.Empty(_roles.Writes);
        }

        [Fact]
        public async Task DeleteRoleAsync_Unknown_Returns404()
        {
            var result = await CreateService().DeleteRoleAsync(new RoleIdDTO { RoleId = 99 });
            Assert.Equal(ErrorCodes.NotFound, result.StatusCode);
        }

        [Fact]
        public async Task DeleteRoleAsync_RoleWithoutUserRoleView_Returns403()
        {
            var result = await CreateService(BusinessAdminUserId).DeleteRoleAsync(new RoleIdDTO { RoleId = CrmRoleId });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
        }

        [Fact]
        public async Task DeleteRoleAsync_OtherDatabaseError_Returns500()
        {
            _roles.WriteException = MySqlExceptions.Create(MySqlErrorCode.DuplicateKeyEntry);
            var result = await CreateService().DeleteRoleAsync(new RoleIdDTO { RoleId = CrmRoleId });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
        }

        [Theory]
        [InlineData("GetRoles", RightsCodes.View)]
        [InlineData("GetRoleById", RightsCodes.View)]
        [InlineData("SaveRole", RightsCodes.Add)]
        [InlineData("UpdateRole", RightsCodes.Edit)]
        [InlineData("DeleteRole", RightsCodes.Delete)]
        public async Task Action_RoleWithoutTheActionRight_Returns403ForThatRightOfTheUserRolePage(string action, string rightCode)
        {
            // The role holds another right of the page, never the one the action needs (View for a write, Add for a read).
            _access.Grant(BusinessAdminRoleId, RightsCodes.UserRolesMenu, rightCode == RightsCodes.View ? RightsCodes.Add : RightsCodes.View);
            var service = CreateService(BusinessAdminUserId);
            var result = action switch
            {
                "GetRoles" => await service.GetRolesAsync(),
                "GetRoleById" => await service.GetRoleByIdAsync(new RoleIdDTO { RoleId = CrmRoleId }),
                "SaveRole" => await service.SaveRoleAsync(new RoleDTO { RoleName = "Auditor" }),
                "UpdateRole" => await service.UpdateRoleAsync(new RoleUpdateDTO { RoleId = CrmRoleId, RoleName = "Auditor" }),
                _ => await service.DeleteRoleAsync(new RoleIdDTO { RoleId = CrmRoleId }),
            };
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(RightsCodes.UserRolesMenu + "/" + rightCode, _access.LastCheck);
        }
    }
}
