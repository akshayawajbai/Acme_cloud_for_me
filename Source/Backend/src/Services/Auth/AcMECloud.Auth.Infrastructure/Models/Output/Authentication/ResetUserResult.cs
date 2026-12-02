namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// A row of the existing forgot-password lookup (QueryText.UserFetchUserId): the user and where the confirmation code can be sent.
    /// Read by the service only; never returned to a client.
    /// </summary>
    public class ResetUserResult
    {
        /// <summary>Gets or sets user_info.USER_ID.</summary>
        public int UserId { get; set; }

        /// <summary>Gets or sets user_info.CONTACT_NO, the mobile number for an SMS.</summary>
        public string? ContactNo { get; set; }

        /// <summary>Gets or sets user_info.EMAIL_ID, the address for an e-mail.</summary>
        public string? EmailId { get; set; }
    }
}
