namespace AcMECloud.Auth.API.Validators.Role
{
    /// <summary>
    /// FluentValidation validator for RoleDTO (Role/SaveRole), included by RoleUpdateDTOValidator: the role name required and at most
    /// RoleLimits.RoleNameMaxLength characters (legacy RoleAdd.aspx box 30).
    /// </summary>
    public class RoleDTOValidator: AbstractValidator<RoleDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RoleDTOValidator"/> class with the role name rules.
        /// </summary>
        public RoleDTOValidator()
        {
            RuleFor(input => input.RoleName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(UserManagementMessages.RoleNameRequired).MaximumLength(RoleLimits.RoleNameMaxLength).WithMessage(UserManagementMessages.RoleNameTooLong);
        }
    }
}
