namespace AcMECloud.Auth.Application.Constants
{
    /// <summary>
    /// User-facing messages of the user, role, rights and profile endpoints (phase Admin 02), returned in ResultArgs.StatusMessage in addition to
    /// the shared ErrorMessages and AuthMessages. Where the existing system had a message (Bosco.Utility MessageCatalog, the legacy pages), its
    /// wording is kept, in Title Case (rule 0.27).
    /// </summary>
    public static class UserManagementMessages
    {
        /// <summary>No user has the identifier.</summary>
        public const string UserNotFound = "User Not Found.";
        /// <summary>The user name is free (User/CheckUserName).</summary>
        public const string UserNameAvailable = "User Name Is Available.";
        /// <summary>The user name is already used (legacy UserAdd lblStatus "Username is Available", which meant that a user has it; unique key UNI_USERNAME).</summary>
        public const string UserNameExists = "User Name Already Exists.";
        /// <summary>A user was added or updated (legacy MessageCatalog.UserSaved, resource USER_SAVED "Utilisateur enregistré").</summary>
        public const string UserSaved = "User Saved.";
        /// <summary>A user was activated (legacy UserView "User Activated").</summary>
        public const string UserActivated = "User Activated.";
        /// <summary>A user was deactivated (legacy UserView "User Deactivated").</summary>
        public const string UserDeactivated = "User Deactivated.";
        /// <summary>A password was reset and mailed (legacy MessageCatalog.ResetPasswordSuccess).</summary>
        public const string PasswordReset = "Password Is Reset Successfully.";
        /// <summary>A password was reset but the mail that carries it could not be sent (the legacy showed the mail error).</summary>
        public const string PasswordResetMailNotSent = "Password Is Reset, But The Mail Could Not Be Sent.";
        /// <summary>Delete of USER_ID 1 (legacy UserView "Cannot Delete Admin User").</summary>
        public const string AdminUserDelete = "Cannot Delete Admin User.";
        /// <summary>Delete of an active user (legacy MessageCatalog.NotActiveUserDelete).</summary>
        public const string ActiveUserDelete = "Cannot Delete Active User.";
        /// <summary>A user was deleted (legacy MessageCatalog.UserDeleted).</summary>
        public const string UserDeleted = "User Deleted.";
        /// <summary>No role has the identifier.</summary>
        public const string RoleNotFound = "Role Not Found.";
        /// <summary>A role was added or renamed (legacy MessageCatalog.RoleSaved).</summary>
        public const string RoleSaved = "Role Saved.";
        /// <summary>A role was deleted (legacy MessageCatalog.UserRoleDeleted).</summary>
        public const string RoleDeleted = "User Role Is Deleted.";
        /// <summary>The role name is already used (unique key Index_Unique_UserRole; the legacy showed "The Record is Available").</summary>
        public const string RoleNameExists = "Role Name Already Exists.";
        /// <summary>A rename or delete of a locked role (the legacy RoleView disables Edit and Delete for Admin and Branch Admin).</summary>
        public const string RoleLocked = "The Admin And Branch Admin Roles Cannot Be Changed.";
        /// <summary>The database refused the delete because users or rights use the role (the legacy showed "Cannot Delete").</summary>
        public const string RoleInUse = "Cannot Delete. The Role Is Used By Users Or Rights.";
        /// <summary>The rights of a role were saved (legacy MessageCatalog.UserRightsSaved).</summary>
        public const string RightsSaved = "User Rights Saved.";
        /// <summary>A saved menu right is not an active right of the admin portal's menu (ADR-016).</summary>
        public const string MenuRightInvalid = "Invalid Menu Right.";
        /// <summary>A saved access level names a menu that is not an active menu entry of the admin portal (ADR-016).</summary>
        public const string MenuInvalid = "Invalid Menu.";
        /// <summary>A saved access level is Read Only on a module (a module is Read/Write or Deny).</summary>
        public const string AccessLevelInvalid = "Invalid Access Level.";
        /// <summary>A saved activity belongs to a page that is not at Read/Write (its own level, or its module at Deny).</summary>
        public const string ActivityNeedsReadWrite = "An Activity Needs Its Page At Read/Write.";
        /// <summary>The own profile was updated (legacy MessageCatalog.ProfileUpdated).</summary>
        public const string ProfileUpdated = "Profile Is Updated.";
        /// <summary>Validation: the user identifier is not positive.</summary>
        public const string UserIdInvalid = "User Is Not Valid.";
        /// <summary>Validation: the first name is empty (legacy "First Name is required").</summary>
        public const string FirstNameRequired = "First Name Is Required.";
        /// <summary>Validation: the first name is longer than UserLimits.FirstNameMaxLength.</summary>
        public const string FirstNameTooLong = "First Name Must Be At Most 50 Characters.";
        /// <summary>Validation: the last name is longer than UserLimits.LastNameMaxLength.</summary>
        public const string LastNameTooLong = "Last Name Must Be At Most 50 Characters.";
        /// <summary>Validation: no role is chosen (legacy "Role is required").</summary>
        public const string RoleRequired = "Role Is Required.";
        /// <summary>Validation: the password breaks the legacy rule of the user form (legacy revPassword text).</summary>
        public const string PasswordPolicy = "Password Must Be 8-10 Characters Long With At Least 1 Numeric, 1 Alphabet And 1 Special Character.";
        /// <summary>Validation: the password is longer than UserLimits.PasswordMaxLength (the legacy box allows 50).</summary>
        public const string PasswordTooLong = "Password Must Be At Most 50 Characters.";
        /// <summary>Validation: the confirmation is empty (legacy "Confirm Password is required").</summary>
        public const string ConfirmPasswordRequired = "Confirm Password Is Required.";
        /// <summary>Validation: the confirmation differs from the password (legacy "Password doesn't match").</summary>
        public const string PasswordMismatch = "Password Doesn't Match.";
        /// <summary>Validation: the address is longer than UserLimits.AddressMaxLength.</summary>
        public const string AddressTooLong = "Address Must Be At Most 250 Characters.";
        /// <summary>Validation: the country code is longer than UserLimits.CountryCodeMaxLength.</summary>
        public const string CountryCodeTooLong = "Country Code Must Be At Most 3 Characters.";
        /// <summary>Validation: the mobile number is empty (legacy "Mobile Number is required").</summary>
        public const string ContactNoRequired = "Mobile Number Is Required.";
        /// <summary>Validation: the mobile number of the user form is not 10 characters (legacy "Maximum 10 digits required.").</summary>
        public const string ContactNoLength = "Maximum 10 Digits Required.";
        /// <summary>Validation: the mobile number of the profile is longer than UserLimits.ContactNoLength.</summary>
        public const string ContactNoTooLong = "Mobile Number Must Be At Most 10 Characters.";
        /// <summary>Validation: the e-mail is empty (legacy "E-mail is required").</summary>
        public const string EmailRequired = "E-Mail Is Required.";
        /// <summary>Validation: the e-mail does not match the legacy pattern (legacy "Invalid E-mail").</summary>
        public const string EmailInvalid = "Invalid E-Mail.";
        /// <summary>Validation: the e-mail of the user form is longer than UserLimits.EmailMaxLength.</summary>
        public const string EmailTooLong = "E-Mail Must Be At Most 240 Characters.";
        /// <summary>Validation: the e-mail of the profile is longer than UserLimits.ProfileEmailMaxLength.</summary>
        public const string ProfileEmailTooLong = "E-Mail Must Be At Most 40 Characters.";
        /// <summary>Validation: the notes are longer than UserLimits.NotesMaxLength.</summary>
        public const string NotesTooLong = "Notes Must Be At Most 250 Characters.";
        /// <summary>Validation: the role name is empty (legacy MessageCatalog.Role.RoleNameFieldEmpty).</summary>
        public const string RoleNameRequired = "Role Name Is Required.";
        /// <summary>Validation: the role name is longer than RoleLimits.RoleNameMaxLength.</summary>
        public const string RoleNameTooLong = "Role Name Must Be At Most 30 Characters.";
        /// <summary>Validation: the list of menu rights is missing.</summary>
        public const string RightsRequired = "Rights Are Required.";
        /// <summary>Validation: a menu right identifier is not positive.</summary>
        public const string MenuRightIdInvalid = "Menu Right Is Not Valid.";
        /// <summary>Validation: the same menu right is listed more than once.</summary>
        public const string MenuRightDuplicate = "A Menu Right Is Listed More Than Once.";
        /// <summary>Validation: more rights than UserRightsLimits.MaxRightsPerSave in one save.</summary>
        public const string RightsTooMany = "Too Many Rights In One Save.";
        /// <summary>Validation: the list of access levels is missing.</summary>
        public const string MenusRequired = "Menus Are Required.";
        /// <summary>Validation: a menu identifier is not positive.</summary>
        public const string MenuIdInvalid = "Menu Is Not Valid.";
        /// <summary>Validation: the same menu is listed more than once.</summary>
        public const string MenuDuplicate = "A Menu Is Listed More Than Once.";
        /// <summary>Validation: an access level is not 0 (Deny), 1 (Read Only) or 2 (Read/Write).</summary>
        public const string AccessLevelOutOfRange = "Access Level Must Be Deny, Read Only Or Read/Write.";
        /// <summary>Validation: more menus than UserRightsLimits.MaxRightsPerSave in one save.</summary>
        public const string MenusTooMany = "Too Many Menus In One Save.";
    }

    /// <summary>
    /// Log templates of the user, role, rights and profile endpoints (phase Admin 02). They carry identifiers only: never a password, a user name
    /// or an e-mail address.
    /// </summary>
    public static class UserManagementLogMessages
    {
        /// <summary>The caller has no valid token, no longer exists or is inactive.</summary>
        public const string CallerRefused = "Request of user {UserId} refused: not signed in, unknown or inactive";
        /// <summary>A token of another portal than Admin called an admin_portal user, role, rights or profile endpoint (ADR-021).</summary>
        public const string PortalRefused = "Request of user {UserId} refused: portal {Portal} is not the admin portal";
        /// <summary>The caller's role does not hold the right.</summary>
        public const string AccessRefused = "User {UserId} with role {RoleId} refused {MenuCode}/{RightCode}";
        /// <summary>A portal user was added.</summary>
        public const string UserAdded = "Portal user added with role {RoleId} by user {UserId}";
        /// <summary>A portal user was updated.</summary>
        public const string UserUpdated = "Portal user {TargetUserId} updated by user {UserId}";
        /// <summary>A portal user was activated or deactivated.</summary>
        public const string UserStatusChanged = "Portal user {TargetUserId} set to status {Status} by user {UserId}";
        /// <summary>A portal user's password was reset.</summary>
        public const string UserPasswordReset = "Password of portal user {TargetUserId} reset by user {UserId}";
        /// <summary>The mail of a password reset could not be sent.</summary>
        public const string UserPasswordMailNotSent = "Password reset mail of portal user {TargetUserId} could not be sent";
        /// <summary>A portal user was deleted.</summary>
        public const string UserDeleted = "Portal user {TargetUserId} deleted by user {UserId}";
        /// <summary>A role was added.</summary>
        public const string RoleAdded = "Role added by user {UserId}";
        /// <summary>A role was renamed.</summary>
        public const string RoleUpdated = "Role {RoleId} renamed by user {UserId}";
        /// <summary>A role was deleted.</summary>
        public const string RoleDeleted = "Role {RoleId} deleted by user {UserId}";
        /// <summary>The database refused a role delete because the role is used.</summary>
        public const string RoleInUse = "Delete of role {RoleId} refused: the role is used by users or rights";
        /// <summary>The rights of a role were saved.</summary>
        public const string RightsSaved = "Rights of role {RoleId} saved by user {UserId}: {Allowed} rights allowed, {Changed} rows changed";
        /// <summary>The own profile was updated.</summary>
        public const string ProfileUpdated = "Profile of user {UserId} updated";
        /// <summary>A user, role, rights or profile operation failed with an exception.</summary>
        public const string OperationFailed = "Error in {Operation} for user {UserId}";
    }
}
