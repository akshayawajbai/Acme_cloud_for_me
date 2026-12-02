namespace AcMECloud.Auth.Infrastructure.Models.Output.User
{
    /// <summary>
    /// A row of the user list (QueryText.UserFetchAll): the columns the legacy grid shows to a portal user (the head-office and branch columns
    /// are hidden for a portal user, as in the legacy).
    /// </summary>
    public class UserListResult
    {
        /// <summary>Gets or sets user_info.USER_ID (the first part of the legacy USER_ID column).</summary>
        public int UserId { get; set; }

        /// <summary>Gets or sets the first and last name; empty when the legacy CONCAT gives NULL (no last name).</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets user_info.USER_NAME.</summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>Gets or sets the name of the user's role.</summary>
        public string Role { get; set; } = string.Empty;

        /// <summary>Gets or sets user_info.CONTACT_NO.</summary>
        public string ContactNo { get; set; } = string.Empty;

        /// <summary>Gets or sets user_info.EMAIL_ID, with ", " between several addresses.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>Gets or sets the legacy status text: "Active" or "Inactive".</summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether the user is active (STATUS 1, the second part of the legacy USER_ID column).</summary>
        public bool IsActive { get; set; }
    }
}
