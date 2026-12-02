namespace AcMECloud.Auth.Application.Constants
{
    /// <summary>
    /// Field limits and fixed values of the user form and the profile (UserController, ProfileController), shared by the validators and the
    /// service. The frontend validators mirror them. Values taken from the existing system are marked "legacy".
    /// </summary>
    public static partial class UserLimits
    {
        /// <summary>The legacy Admin user (USER_ID 1): it cannot be deleted and its role is never changed.</summary>
        public const int AdminUserId = 1;
        /// <summary>Longest first name (user_info.FIRSTNAME varchar 50, legacy box 50).</summary>
        public const int FirstNameMaxLength = SsoColumnLengths.FirstName;
        /// <summary>Longest last name (user_info.LASTNAME varchar 50, legacy box 50).</summary>
        public const int LastNameMaxLength = SsoColumnLengths.LastName;
        /// <summary>Longest user name (user_info.USER_NAME varchar 50, legacy box 50).</summary>
        public const int UserNameMaxLength = SsoColumnLengths.UserName;
        /// <summary>Longest password of the user form (legacy box 50; the encrypted value fits user_info.PASSWORD varchar 250).</summary>
        public const int PasswordMaxLength = 50;
        /// <summary>
        /// The legacy password rule of the user form (UserAdd.aspx revPassword), copied unchanged: at least 8 characters with a letter, a digit
        /// and one of $ @ ! % * # ? &amp;, and only those characters.
        /// </summary>
        public const string PasswordPattern = "^(?=.*[A-Za-z])(?=.*\\d)(?=.*[$@$!%*#?&])[A-Za-z\\d$@$!%*#?&]{8,}$";
        /// <summary>Longest address (user_info.ADDRESS varchar 250, legacy box 250).</summary>
        public const int AddressMaxLength = SsoColumnLengths.Address;
        /// <summary>Longest country code (legacy box 3; user_info.COUNTRY_CODE is varchar 5).</summary>
        public const int CountryCodeMaxLength = 3;
        /// <summary>Length of the mobile number: exactly 10 characters on the user form (legacy rvftxtContact), at most 10 on the profile (legacy box).</summary>
        public const int ContactNoLength = 10;
        /// <summary>Longest e-mail of the user form (legacy box 240; user_info.EMAIL_ID is varchar 250).</summary>
        public const int EmailMaxLength = 240;
        /// <summary>Longest e-mail of the profile (legacy box 40).</summary>
        public const int ProfileEmailMaxLength = 40;
        /// <summary>Longest notes (user_info.NOTES varchar 250, legacy box 250).</summary>
        public const int NotesMaxLength = SsoColumnLengths.Notes;
        /// <summary>The legacy e-mail rule of the user form (UserAdd.aspx reMail), copied unchanged: one or more addresses separated by commas.</summary>
        public const string EmailListPattern = "^((\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*)*([,])*)*$";
        /// <summary>The legacy e-mail rule of the profile (UserProfile.aspx reMail), copied unchanged and anchored as the legacy validator matches the whole value.</summary>
        public const string ProfileEmailPattern = "^\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$";

        /// <summary>
        /// Gets the compiled <see cref="EmailListPattern"/>. It is non-backtracking, so the nested repetitions of the legacy pattern cannot make a
        /// long value slow (the match result is the same).
        /// </summary>
        [GeneratedRegex(EmailListPattern, RegexOptions.NonBacktracking | RegexOptions.CultureInvariant)]
        public static partial Regex EmailListRegex { get; }

        /// <summary>
        /// Gets the compiled <see cref="ProfileEmailPattern"/>, non-backtracking like <see cref="EmailListRegex"/>.
        /// </summary>
        [GeneratedRegex(ProfileEmailPattern, RegexOptions.NonBacktracking | RegexOptions.CultureInvariant)]
        public static partial Regex ProfileEmailRegex { get; }
    }

    /// <summary>
    /// Field limits and fixed values of the role form (RoleController).
    /// </summary>
    public static class RoleLimits
    {
        /// <summary>Longest role name (legacy box 30; user_role.USERROLE is varchar 50).</summary>
        public const int RoleNameMaxLength = 30;
        /// <summary>The role names the legacy RoleView.aspx locks (no Edit, no Delete), compared exactly as the legacy grid compares them.</summary>
        public static readonly IReadOnlyList<string> LockedRoleNames = ["Admin", "Branch Admin"];
    }

    /// <summary>
    /// Field limits of the User Rights save (UserRightsController).
    /// </summary>
    public static class UserRightsLimits
    {
        /// <summary>Most access levels, and most activities, in one save (19 menu entries and 19 activities exist today; a bound against oversized bodies).</summary>
        public const int MaxRightsPerSave = 500;
    }

    /// <summary>
    /// The menu rights that guard the actions of the user management pages (ADR-016: acme_menu.MENU_CODE and acme_menu_right.RIGHT_CODE, seeded by
    /// Source/Database/admin_portal/001-acme-menu.sql). The Admin role passes every check without rows.
    /// </summary>
    public static class RightsCodes
    {
        /// <summary>The User page (menu User, submenu User).</summary>
        public const string UsersMenu = "User.Users";
        /// <summary>The User Role page.</summary>
        public const string UserRolesMenu = "User.UserRoles";
        /// <summary>The User Rights page.</summary>
        public const string UserRightsMenu = "User.UserRights";
        /// <summary>See the page and its data.</summary>
        public const string View = AcmeMenuCodes.ViewRightCode;
        /// <summary>Add a record.</summary>
        public const string Add = "Add";
        /// <summary>Edit a record.</summary>
        public const string Edit = "Edit";
        /// <summary>Activate or deactivate a record.</summary>
        public const string Status = "Status";
        /// <summary>Reset a user's password.</summary>
        public const string ResetPassword = "ResetPassword";
        /// <summary>Delete a record.</summary>
        public const string Delete = "Delete";
        /// <summary>Save the rights of a role.</summary>
        public const string Save = "Save";
    }
}
