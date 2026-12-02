namespace AcMECloud.Auth.Infrastructure.Models.Output.Access
{
    /// <summary>
    /// The signed-in user as user_info holds it now (QueryText.UserFetch): the role and the status the access check reads afresh instead of
    /// trusting the token.
    /// </summary>
    public class CallerResult
    {
        /// <summary>Gets or sets user_info.USER_ID.</summary>
        public int UserId { get; set; }

        /// <summary>Gets or sets user_info.ROLE_ID.</summary>
        public int RoleId { get; set; }

        /// <summary>Gets or sets user_info.STATUS (1 active, 0 inactive).</summary>
        public int Status { get; set; }
    }
}
