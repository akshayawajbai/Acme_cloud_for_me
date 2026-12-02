namespace AcMECloud.Auth.API.Validators.Role
{
    /// <summary>
    /// FluentValidation validator for RoleIdDTO (Role/GetRoleById, Role/DeleteRole, UserRights/GetRightsByRole): a positive role identifier.
    /// </summary>
    public class RoleIdDTOValidator: AbstractValidator<RoleIdDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RoleIdDTOValidator"/> class with the identifier rule.
        /// </summary>
        public RoleIdDTOValidator()
        {
            RuleFor(input => input.RoleId).GreaterThan(0).WithMessage(AuthMessages.RoleIdInvalid);
        }
    }
}
