namespace AcMECloud.Auth.Infrastructure.Models.Input.User
{
    /// <summary>
    /// Body of User/UpdateUserStatus: the user and the status to set (the legacy status toggle of the user list).
    /// </summary>
    public class UserStatusDTO: UserIdDTO
    {
        /// <summary>
        /// Gets or sets a value indicating whether the user is activated (STATUS 1) or deactivated (STATUS 0).
        /// </summary>
        public bool IsActive { get; set; }
    }
}
