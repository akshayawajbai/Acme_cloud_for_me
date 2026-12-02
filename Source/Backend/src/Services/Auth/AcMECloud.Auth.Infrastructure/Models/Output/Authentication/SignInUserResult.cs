namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// A user found by the sign-in user source (ISignInUserSource): the session user plus the login name, the portal the user belongs to and
    /// every role the user holds. Never serialized to a client as a whole.
    /// </summary>
    public class SignInUserResult: SessionUserResult
    {
        /// <summary>
        /// Gets or sets a value indicating whether the user must change the password before using the portal (legacy user_info.PASSWORD_STATUS = 0).
        /// </summary>
        public bool MustChangePassword { get; set; }

        /// <summary>
        /// Gets or sets the login name written into the token's UserName claim.
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the portal the user is sent to after the sign-in: "Admin", "HeadOffice" or "BranchOffice".
        /// </summary>
        public string Portal { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the roles the user holds (the default role, RoleId, is one of them).
        /// </summary>
        public List<SessionRoleResult> Roles { get; set; } = [];

        /// <summary>
        /// Gets or sets the head office code of the user (user_info.HEAD_OFFICE_CODE), written into the token HeadOfficeCode claim.
        /// </summary>
        public string HeadOfficeCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the branch code of the user (user_info.BRANCH_CODE), written into the token BranchCode claim.
        /// </summary>
        public string BranchCode { get; set; } = string.Empty;
    }
}
