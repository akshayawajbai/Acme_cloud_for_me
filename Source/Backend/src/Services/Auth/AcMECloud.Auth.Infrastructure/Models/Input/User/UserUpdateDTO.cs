namespace AcMECloud.Auth.Infrastructure.Models.Input.User
{
    /// <summary>
    /// Body of User/UpdateUser (legacy UserAdd.aspx, existing user): the user form without the user name and the password, which the legacy edit
    /// hides and keeps.
    /// </summary>
    public class UserUpdateDTO: UserBaseDTO
    {
        /// <summary>
        /// Gets or sets user_info.USER_ID of the user to update.
        /// </summary>
        public int UserId { get; set; }
    }
}
