namespace AcMECloud.Auth.API.Validators.User
{
    /// <summary>
    /// FluentValidation validator for UserBaseDTO, included by UserAddDTOValidator and UserUpdateDTOValidator: the rules of the legacy user form
    /// (UserAdd.aspx): first name required (50), last name (50), role chosen, address (250), country code (3), mobile number required and exactly
    /// 10 characters, e-mail required (240) matching the legacy list pattern, notes (250).
    /// </summary>
    public class UserBaseDTOValidator: AbstractValidator<UserBaseDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserBaseDTOValidator"/> class with the legacy user form rules.
        /// </summary>
        public UserBaseDTOValidator()
        {
            RuleFor(input => input.FirstName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(UserManagementMessages.FirstNameRequired).MaximumLength(UserLimits.FirstNameMaxLength).WithMessage(UserManagementMessages.FirstNameTooLong);
            RuleFor(input => input.LastName).MaximumLength(UserLimits.LastNameMaxLength).WithMessage(UserManagementMessages.LastNameTooLong);
            RuleFor(input => input.RoleId).GreaterThan(0).WithMessage(UserManagementMessages.RoleRequired);
            RuleFor(input => input.Address).MaximumLength(UserLimits.AddressMaxLength).WithMessage(UserManagementMessages.AddressTooLong);
            RuleFor(input => input.CountryCode).MaximumLength(UserLimits.CountryCodeMaxLength).WithMessage(UserManagementMessages.CountryCodeTooLong);
            RuleFor(input => input.ContactNo).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(UserManagementMessages.ContactNoRequired).Length(UserLimits.ContactNoLength).WithMessage(UserManagementMessages.ContactNoLength);
            RuleFor(input => input.EmailId).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(UserManagementMessages.EmailRequired).MaximumLength(UserLimits.EmailMaxLength).WithMessage(UserManagementMessages.EmailTooLong).Matches(UserLimits.EmailListRegex).WithMessage(UserManagementMessages.EmailInvalid);
            RuleFor(input => input.Notes).MaximumLength(UserLimits.NotesMaxLength).WithMessage(UserManagementMessages.NotesTooLong);
        }
    }
}
