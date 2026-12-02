namespace AcMECloud.Auth.Infrastructure.Models.Input.User
{
    /// <summary>
    /// The identifier of one portal user: the query of User/GetUserById and User/DeleteUser, and the body of User/ResetUserPassword.
    /// </summary>
    public class UserIdDTO
    {
        /// <summary>
        /// Gets or sets user_info.USER_ID.
        /// </summary>
        public int UserId { get; set; }
    }
}
