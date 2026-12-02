namespace AcMECloud.Auth.API.Validators.Authentication
{
    /// <summary>
    /// FluentValidation validator for SwitchRoleDTO (Authentication/SwitchRole): the role identifier is greater than zero. Whether the user holds
    /// the role is a business rule of the service.
    /// </summary>
    public class SwitchRoleDTOValidator: AbstractValidator<SwitchRoleDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SwitchRoleDTOValidator"/> class with the role rule.
        /// </summary>
        public SwitchRoleDTOValidator()
        {
            RuleFor(input => input.RoleId).GreaterThan(0).WithMessage(AuthMessages.RoleIdInvalid);
        }
    }
}
