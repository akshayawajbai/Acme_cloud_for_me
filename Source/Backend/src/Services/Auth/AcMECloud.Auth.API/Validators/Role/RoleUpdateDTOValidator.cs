namespace AcMECloud.Auth.API.Validators.Role
{
    /// <summary>
    /// FluentValidation validator for RoleUpdateDTO (Role/UpdateRole): the rules of RoleDTOValidator and a positive role identifier.
    /// </summary>
    public class RoleUpdateDTOValidator: AbstractValidator<RoleUpdateDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RoleUpdateDTOValidator"/> class with the rename rules.
        /// </summary>
        public RoleUpdateDTOValidator()
        {
            Include(new RoleDTOValidator());
            RuleFor(input => input.RoleId).GreaterThan(0).WithMessage(AuthMessages.RoleIdInvalid);
        }
    }
}
