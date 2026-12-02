namespace AcMECloud.Auth.Infrastructure.Models.Output.Role
{
    /// <summary>
    /// A role of the role list and the role form, with whether it is locked (the legacy RoleView disables Edit and Delete for the roles named
    /// "Admin" and "Branch Admin").
    /// </summary>
    public class RoleListResult: RoleResult
    {
        /// <summary>Gets or sets a value indicating whether the role cannot be renamed or deleted; set by the service.</summary>
        public bool IsLocked { get; set; }
    }
}
