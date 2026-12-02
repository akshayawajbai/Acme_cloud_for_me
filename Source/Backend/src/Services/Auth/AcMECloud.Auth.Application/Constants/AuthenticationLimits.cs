namespace AcMECloud.Auth.Application.Constants
{
    /// <summary>
    /// Field limits and fixed values of the sign-in (AuthenticationController), shared by the validators and the service. The frontend validators
    /// of sso-login (Authentication.validator.ts) and of the portals mirror them. Values taken from the existing system are marked "legacy".
    /// </summary>
    public static class AuthenticationLimits
    {
        /// <summary>Longest head-office code accepted (head_office.HEAD_OFFICE_CODE is varchar 6; "portal" is 6 characters).</summary>
        public const int HeadOfficeCodeMaxLength = SsoColumnLengths.HeadOfficeCode;
        /// <summary>Longest user name accepted (user_info.USER_NAME is varchar 50).</summary>
        public const int UserNameMaxLength = SsoColumnLengths.UserName;
        /// <summary>
        /// Longest password accepted. user_info.PASSWORD is varchar 250 and the sign-in compares it with the password encrypted once and, as the
        /// legacy does, encrypted twice; a password of at most 100 ASCII characters keeps even the double-encrypted Base64 (216 characters) within
        /// 250. The legacy forms set no maximum.
        /// </summary>
        public const int PasswordMaxLength = 100;
        /// <summary>
        /// The legacy password rule (ChangePassword.aspx, ForgotPassword.aspx revPassword), copied unchanged: at least 8 characters with a letter,
        /// a digit and one of $ @ ! % ^ ( ) * # ? &amp;, and only those characters. In the class "()-*" is the range from ")" to "*", so a hyphen
        /// is not allowed.
        /// </summary>
        public const string PasswordPattern = "^(?=.*[A-Za-z])(?=.*\\d)(?=.*[$@$!%^()-*#?&])[A-Za-z\\d$@$!%^()-*#?&]{8,}$";
        /// <summary>The pattern of a forgot-password confirmation code: 4 digits (legacy CommonMethod.GetSecurityKey).</summary>
        public const string ResetCodePattern = "^[0-9]{4}$";
        /// <summary>Number of digits of a forgot-password confirmation code (legacy).</summary>
        public const int ResetCodeDigits = 4;
        /// <summary>Lifetime of a forgot-password confirmation code in minutes: the legacy page kept it in the session, whose timeout is 300 minutes.</summary>
        public const int ResetCodeLifetimeMinutes = 300;
        /// <summary>Wrong confirmation codes allowed for one sent code; at this count the code is cleared and a new one must be sent (owner decision 2026-11-26, not legacy).</summary>
        public const int ResetCodeMaxAttempts = 5;
        /// <summary>Longest one-time SSO code accepted (the codes issued are 64 characters).</summary>
        public const int SsoCodeMaxLength = 512;
        /// <summary>Number of random bytes of a one-time SSO code (64 hexadecimal characters, URL safe).</summary>
        public const int SsoCodeBytes = 32;
        /// <summary>Lifetime of a one-time SSO code, in seconds (two minutes).</summary>
        public const int SsoCodeLifetimeSeconds = 120;
        /// <summary>The head-office code of the admin portal (legacy: the sign-in lower-cases the code and compares it with "portal").</summary>
        public const string PortalHeadOfficeCode = "portal";
        /// <summary>The legacy Admin role (user_role.USERROLE_ID 1, enum UserRole.Admin), which holds every right.</summary>
        public const int AdminRoleId = 1;
        /// <summary>The legacy BranchAdmin role (enum UserRole.BranchAdmin 2): with role 1, it skips every rights check of a head-office or branch user (legacy HomeLoginMaster.mnuTop_DataBound, ADR-022).</summary>
        public const int BranchAdminRoleId = 2;
    }

    /// <summary>
    /// The ways a forgot-password confirmation code is sent (legacy ConfirmationMode), as the API names them.
    /// </summary>
    public static class ResetCodeChannels
    {
        /// <summary>By SMS to user_info.CONTACT_NO.</summary>
        public const string Sms = "Sms";
        /// <summary>By e-mail to user_info.EMAIL_ID.</summary>
        public const string Email = "Email";
        /// <summary>Every channel, compared case-sensitively.</summary>
        public static readonly IReadOnlyList<string> All = [Sms, Email];
    }

    /// <summary>
    /// The portals a user can be sent to, as the frontend apps name them (src/app/config/sso.ts, PORTAL_CODES).
    /// </summary>
    public static class SsoPortals
    {
        /// <summary>The Admin portal (admin app, port 5202).</summary>
        public const string Admin = Constant.PortalName.Admin;
        /// <summary>The Head Office portal (head-office app, port 5203).</summary>
        public const string HeadOffice = Constant.PortalName.HeadOffice;
        /// <summary>The Branch Office portal (branch-office app, port 5204).</summary>
        public const string BranchOffice = Constant.PortalName.BranchOffice;
        /// <summary>Every portal name, compared case-sensitively.</summary>
        public static readonly IReadOnlyList<string> All = Constant.PortalName.All;
    }
}
