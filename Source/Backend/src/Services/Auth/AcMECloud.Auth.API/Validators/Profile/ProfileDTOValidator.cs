namespace AcMECloud.Auth.API.Validators.Profile
{
    /// <summary>
    /// FluentValidation validator for ProfileDTO (Profile/UpdateMyProfile): the rules of the legacy UserProfile.aspx: first name required (50),
    /// last name (50), address (250), country code (3), mobile number required and at most 10 characters, one e-mail required (40) matching the
    /// legacy profile pattern, notes (250).
    /// </summary>
    public class ProfileDTOValidator: AbstractValidator<ProfileDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileDTOValidator"/> class with the legacy profile rules.
        /// </summary>
        public ProfileDTOValidator()
        {
            RuleFor(input => input.FirstName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(UserManagementMessages.FirstNameRequired).MaximumLength(UserLimits.FirstNameMaxLength).WithMessage(UserManagementMessages.FirstNameTooLong);
            RuleFor(input => input.LastName).MaximumLength(UserLimits.LastNameMaxLength).WithMessage(UserManagementMessages.LastNameTooLong);
            RuleFor(input => input.Address).MaximumLength(UserLimits.AddressMaxLength).WithMessage(UserManagementMessages.AddressTooLong);
            RuleFor(input => input.CountryCode).MaximumLength(UserLimits.CountryCodeMaxLength).WithMessage(UserManagementMessages.CountryCodeTooLong);
            RuleFor(input => input.ContactNo).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(UserManagementMessages.ContactNoRequired).MaximumLength(UserLimits.ContactNoLength).WithMessage(UserManagementMessages.ContactNoTooLong);
            RuleFor(input => input.EmailId).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(UserManagementMessages.EmailRequired).MaximumLength(UserLimits.ProfileEmailMaxLength).WithMessage(UserManagementMessages.ProfileEmailTooLong).Matches(UserLimits.ProfileEmailRegex).WithMessage(UserManagementMessages.EmailInvalid);
            RuleFor(input => input.Notes).MaximumLength(UserLimits.NotesMaxLength).WithMessage(UserManagementMessages.NotesTooLong);
        }
    }
}
