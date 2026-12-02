namespace AcMECloud.Auth.API.Tests.Validators.UserRights
{
    /// <summary>
    /// Tests for <see cref="RoleRightsDTOValidator"/>: a positive role; a list of access levels that is present, holds at most
    /// UserRightsLimits.MaxRightsPerSave items, each with a positive menu (none twice) and a level of Deny, Read Only or Read/Write; a list of
    /// activity identifiers that is present, holds at most UserRightsLimits.MaxRightsPerSave items, each positive and none twice.
    /// </summary>
    public sealed class RoleRightsDTOValidatorTests
    {
        private readonly RoleRightsDTOValidator _validator = new();

        /// <summary>
        /// An access level of the body.
        /// </summary>
        private static RoleMenuAccessDTO Level(int menuId, int accessLevel)
        {
            return new RoleMenuAccessDTO { MenuId = menuId, AccessLevel = accessLevel };
        }

        [Fact]
        public void Validate_ValidInput_HasNoErrors()
        {
            var input = new RoleRightsDTO { RoleId = 11, Menus = [Level(2, AcmeMenuCodes.AccessReadWrite), Level(7, AcmeMenuCodes.AccessReadOnly), Level(8, AcmeMenuCodes.AccessDeny)], MenuRightIds = [3, 13] };
            Assert.True(_validator.Validate(input).IsValid);
        }

        [Fact]
        public void Validate_EmptyLists_HasNoErrors()
        {
            Assert.True(_validator.Validate(new RoleRightsDTO { RoleId = 11 }).IsValid);
        }

        [Fact]
        public void Validate_RoleNotPositive_GivesTheMessage()
        {
            Assert.Equal(AuthMessages.RoleIdInvalid, Assert.Single(_validator.Validate(new RoleRightsDTO()).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_MenusMissing_GivesTheMessage()
        {
            Assert.Equal(UserManagementMessages.MenusRequired, Assert.Single(_validator.Validate(new RoleRightsDTO { RoleId = 11, Menus = null! }).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_TooManyMenus_GivesTheMessage()
        {
            var input = new RoleRightsDTO { RoleId = 11, Menus = [.. Enumerable.Range(1, UserRightsLimits.MaxRightsPerSave + 1).Select(id => Level(id, AcmeMenuCodes.AccessReadWrite))] };
            Assert.Equal(UserManagementMessages.MenusTooMany, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_SameMenuTwice_GivesTheMessage()
        {
            var input = new RoleRightsDTO { RoleId = 11, Menus = [Level(2, AcmeMenuCodes.AccessReadWrite), Level(2, AcmeMenuCodes.AccessDeny)] };
            Assert.Equal(UserManagementMessages.MenuDuplicate, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-4)]
        public void Validate_MenuNotPositive_GivesTheMessage(int menuId)
        {
            var input = new RoleRightsDTO { RoleId = 11, Menus = [Level(menuId, AcmeMenuCodes.AccessReadWrite)] };
            Assert.Equal(UserManagementMessages.MenuIdInvalid, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(3)]
        public void Validate_AccessLevelOutOfRange_GivesTheMessage(int accessLevel)
        {
            var input = new RoleRightsDTO { RoleId = 11, Menus = [Level(2, accessLevel)] };
            Assert.Equal(UserManagementMessages.AccessLevelOutOfRange, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_ActivitiesMissing_GivesTheMessage()
        {
            Assert.Equal(UserManagementMessages.RightsRequired, Assert.Single(_validator.Validate(new RoleRightsDTO { RoleId = 11, MenuRightIds = null! }).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_TooManyActivities_GivesTheMessage()
        {
            var input = new RoleRightsDTO { RoleId = 11, MenuRightIds = [.. Enumerable.Range(1, UserRightsLimits.MaxRightsPerSave + 1)] };
            Assert.Equal(UserManagementMessages.RightsTooMany, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
        }

        [Fact]
        public void Validate_SameActivityTwice_GivesTheMessage()
        {
            Assert.Equal(UserManagementMessages.MenuRightDuplicate, Assert.Single(_validator.Validate(new RoleRightsDTO { RoleId = 11, MenuRightIds = [2, 3, 2] }).Errors).ErrorMessage);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-4)]
        public void Validate_ActivityNotPositive_GivesTheMessage(int id)
        {
            Assert.Equal(UserManagementMessages.MenuRightIdInvalid, Assert.Single(_validator.Validate(new RoleRightsDTO { RoleId = 11, MenuRightIds = [2, id] }).Errors).ErrorMessage);
        }
    }
}
