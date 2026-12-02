namespace AcMECloud.Auth.Application.Constants
{
    /// <summary>
    /// Auth-specific status codes returned in ResultArgs.StatusCode, in addition to the shared ErrorCodes.
    /// </summary>
    public static class AuthErrorCodes
    {
        /// <summary>The asked sign-in or channel is not available yet (BaseController answers HTTP 503 with the message).</summary>
        public const int ServiceUnavailable = 503;
    }

    /// <summary>
    /// Auth-specific user-facing messages returned in ResultArgs.StatusMessage, in addition to the shared ErrorMessages. Where the existing
    /// system had a message (Bosco.Utility MessageCatalog, the legacy login page), its wording is kept, in Title Case (rule 0.27).
    /// </summary>
    public static class AuthMessages
    {
        /// <summary>A real head-office code was given: the head-office portal sign-in is a later migration project.</summary>
        public const string SignInNotAvailable = "Sign-In Is Not Available Yet.";
        /// <summary>The one answer for an unknown head-office code, an unknown or inactive user and a wrong password (legacy login message 3).</summary>
        public const string InvalidCredentials = "Invalid User Name And Password.";
        /// <summary>A sign-in or a code exchange succeeded.</summary>
        public const string SignedIn = "Signed In Successfully.";
        /// <summary>A one-time code is unknown, used, expired or was issued for another portal.</summary>
        public const string SsoCodeInvalid = "Sign-In Code Is Not Valid Or Has Expired. Sign In Again.";
        /// <summary>A role switch succeeded.</summary>
        public const string RoleSwitched = "Role Switched Successfully.";
        /// <summary>The signed-in user asked for a role the user does not hold.</summary>
        public const string RoleNotAssigned = "This Role Is Not Assigned To You.";
        /// <summary>Forgot password, step 1: the user name exists; the user chooses SMS or e-mail next.</summary>
        public const string ChooseResetChannel = "Choose How To Receive The Confirmation Code.";
        /// <summary>Forgot password: no active user has this user name (legacy MessageCatalog.EnterCorrectUserName).</summary>
        public const string UserNameIncorrect = "Please Enter Correct Username.";
        /// <summary>Forgot password, step 2: the confirmation code was sent.</summary>
        public const string ResetCodeSent = "Confirmation Code Sent.";
        /// <summary>Forgot password, step 2: SMS was chosen but no SMS gateway is configured yet.</summary>
        public const string SmsNotAvailable = "SMS Is Not Available Yet.";
        /// <summary>Forgot password, step 2: the mail could not be sent (sending is off, or the SMTP server refused it).</summary>
        public const string ResetCodeNotSent = "Confirmation Code Could Not Be Sent.";
        /// <summary>Forgot password, step 3: the code matches.</summary>
        public const string ResetCodeVerified = "Confirmation Code Verified.";
        /// <summary>Forgot password: the code is wrong, expired or was not verified (legacy MessageCatalog.EnterCorrectConfirmationCode).</summary>
        public const string ResetCodeIncorrect = "Please Enter Correct Confirmation Code.";
        /// <summary>Forgot password: the code was typed wrong AuthenticationLimits.ResetCodeMaxAttempts times and was cleared.</summary>
        public const string ResetCodeAttemptsExceeded = "Too Many Wrong Confirmation Codes. Send A New Code.";
        /// <summary>Forgot password and Change Password succeeded (legacy MessageCatalog.ChangedPassword).</summary>
        public const string PasswordChanged = "Your Password Has Been Changed Successfully.";
        /// <summary>Change Password: the current password is wrong (legacy MessageCatalog.EnterCorrectPassword).</summary>
        public const string CurrentPasswordIncorrect = "Please Enter Correct Old Password.";
        /// <summary>Validation: the head-office code is empty.</summary>
        public const string HeadOfficeCodeRequired = "Head Office Code Is Required.";
        /// <summary>Validation: the head-office code is longer than AuthenticationLimits.HeadOfficeCodeMaxLength.</summary>
        public const string HeadOfficeCodeTooLong = "Head Office Code Is Too Long.";
        /// <summary>Validation: the user name is empty (legacy "Username is empty").</summary>
        public const string UserNameRequired = "User Name Is Required.";
        /// <summary>Validation: the user name is longer than AuthenticationLimits.UserNameMaxLength.</summary>
        public const string UserNameTooLong = "User Name Is Too Long.";
        /// <summary>Validation: the password (sign-in, current password) is empty (legacy "Password is required.").</summary>
        public const string PasswordRequired = "Password Is Required.";
        /// <summary>Validation: a password is longer than AuthenticationLimits.PasswordMaxLength.</summary>
        public const string PasswordTooLong = "Password Is Too Long.";
        /// <summary>Validation: the new password is empty (legacy "New Password is required.").</summary>
        public const string NewPasswordRequired = "New Password Is Required.";
        /// <summary>Validation: the new password breaks the legacy rule (legacy text of revPassword, unchanged in meaning).</summary>
        public const string NewPasswordPolicy = "Password Must Be 8-10 Characters Long With At Least One Numeric, 1 Alphabet And 1 Special Character.";
        /// <summary>Validation: the confirmation is empty (legacy "Confirm New Password is required.").</summary>
        public const string ConfirmPasswordRequired = "Confirm New Password Is Required.";
        /// <summary>Validation: the confirmation differs from the new password (legacy NewPasswordCompare).</summary>
        public const string ConfirmPasswordMismatch = "The Confirm New Password Must Match The New Password Entry.";
        /// <summary>Validation: the channel is neither SMS nor e-mail.</summary>
        public const string ResetChannelInvalid = "Choose SMS Or Email.";
        /// <summary>Validation: the confirmation code is empty.</summary>
        public const string ResetCodeRequired = "Confirmation Code Is Required.";
        /// <summary>Validation: the confirmation code is not 4 digits.</summary>
        public const string ResetCodeFormat = "Confirmation Code Must Be 4 Digits.";
        /// <summary>Validation: the one-time code is empty.</summary>
        public const string SsoCodeRequired = "Sign-In Code Is Required. Sign In Again.";
        /// <summary>Validation: the one-time code is longer than AuthenticationLimits.SsoCodeMaxLength.</summary>
        public const string SsoCodeTooLong = "Sign-In Code Is Not Valid. Sign In Again.";
        /// <summary>Validation: the portal is not one of SsoPortals.All.</summary>
        public const string PortalInvalid = "Portal Is Not Valid.";
        /// <summary>Validation: the role identifier is not positive.</summary>
        public const string RoleIdInvalid = "Role Is Not Valid.";
    }

    /// <summary>
    /// Log templates written by the Auth service. They carry identifiers only: never a password, a code, a token, a user name or an e-mail address.
    /// </summary>
    public static class AuthLogMessages
    {
        /// <summary>A sign-in was refused; the user name is logged only as its SHA-256 hash.</summary>
        public const string SignInRefused = "Sign-in refused for the user name with hash {UserNameHash}";
        /// <summary>A head-office sign-in or session could not reach its head office: no usable DB_NAME, no HeadOfficeDatabase settings, or the database did not answer (ADR-020, no fallback).</summary>
        public const string HeadOfficeNotAvailable = "Head office {HeadOfficeCode} is not available: its database is not configured or not reachable";
        /// <summary>A head-office sign-in named a head office that is registered but not activated (refused, ADR-020).</summary>
        public const string HeadOfficeNotActivated = "Sign-in refused: head office {HeadOfficeCode} is not activated";
        /// <summary>A user with a branch code tried the head-office sign-in (refused, HO-Q12).</summary>
        public const string BranchUserRefused = "Head-office sign-in refused for user {UserId} of head office {HeadOfficeCode}: the user belongs to a branch";
        /// <summary>A session call came with a token of no portal this service can serve it for.</summary>
        public const string SessionPortalRefused = "Session call of user {UserId} refused: portal {Portal} is not served";
        /// <summary>A one-time code was issued.</summary>
        public const string SsoCodeIssued = "Sign-in code issued to user {UserId} for portal {Portal}";
        /// <summary>A one-time code was unknown, used or expired.</summary>
        public const string SsoCodeRefused = "Sign-in code refused for portal {Portal}: unknown, used or expired";
        /// <summary>A one-time code was presented by another portal than the one it was issued for.</summary>
        public const string SsoCodePortalMismatch = "Sign-in code of user {UserId} issued for portal {IssuedPortal} refused for portal {RequestedPortal}";
        /// <summary>A session (token) was issued.</summary>
        public const string SessionIssued = "Session issued to user {UserId} with role {RoleId}";
        /// <summary>A role switch was refused.</summary>
        public const string RoleSwitchRefused = "User {UserId} asked for role {RoleId}, which is not assigned";
        /// <summary>A forgot-password confirmation code was sent.</summary>
        public const string ResetCodeSent = "Forgot-password confirmation code sent to user {UserId} by {Channel}";
        /// <summary>A forgot-password confirmation code could not be sent.</summary>
        public const string ResetCodeNotSent = "Forgot-password confirmation code for user {UserId} could not be sent by {Channel}";
        /// <summary>A forgot-password confirmation code was cleared after too many wrong tries.</summary>
        public const string ResetCodeAttemptsExceeded = "Forgot-password confirmation code of user {UserId} cleared after {Attempts} wrong tries";
        /// <summary>A password was changed.</summary>
        public const string PasswordChanged = "Password of user {UserId} changed";
        /// <summary>A Change Password was refused because the current password did not match.</summary>
        public const string CurrentPasswordRefused = "Change Password of user {UserId} refused: the current password does not match";
        /// <summary>The sign-in failed with an exception.</summary>
        public const string SignInFailed = "Error while signing in";
        /// <summary>The code exchange failed with an exception.</summary>
        public const string ExchangeSsoCodeFailed = "Error while exchanging a sign-in code";
        /// <summary>The role switch failed with an exception.</summary>
        public const string SwitchRoleFailed = "Error while switching the role of user {UserId}";

        /// <summary>Error log: reading the signed-in user's current menu and rights failed.</summary>
        public const string GetMyAccessFailed = "Error while reading the menu and rights of user {UserId}";
        /// <summary>A forgot-password step failed with an exception.</summary>
        public const string ForgotPasswordFailed = "Error in a forgot-password step";
        /// <summary>The Change Password failed with an exception.</summary>
        public const string ChangePasswordFailed = "Error while changing the password of user {UserId}";
    }
}
