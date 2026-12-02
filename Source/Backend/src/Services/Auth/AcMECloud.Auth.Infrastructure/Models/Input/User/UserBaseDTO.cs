namespace AcMECloud.Auth.Infrastructure.Models.Input.User
{
    /// <summary>
    /// The fields every save of the user form has (legacy UserAdd.aspx): the personal fields and the role.
    /// </summary>
    public class UserBaseDTO: ProfileDTO
    {
        /// <summary>
        /// Gets or sets user_info.ROLE_ID: one of User/GetRoleOptions.
        /// </summary>
        public int RoleId { get; set; }
    }
}
