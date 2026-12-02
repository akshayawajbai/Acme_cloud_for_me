namespace AcMECloud.Auth.Infrastructure.Models.Output.User
{
    /// <summary>
    /// One portal user for the user form (User/GetUserById, QueryText.UserFetch): the profile fields with the identifier, the role and the
    /// status. Never the password.
    /// </summary>
    public class UserDetailResult: ProfileResult
    {
        /// <summary>Gets or sets user_info.USER_ID.</summary>
        public int UserId { get; set; }

        /// <summary>Gets or sets user_info.ROLE_ID.</summary>
        public int RoleId { get; set; }

        /// <summary>Gets or sets user_info.STATUS (1 active, 0 inactive).</summary>
        public int Status { get; set; }
    }
}
