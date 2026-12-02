namespace AcMECloud.Auth.API.Tests.Validators.Profile
{
    /// <summary>
    /// Tests for <see cref="ProfileDTOValidator"/>: the legacy profile rules (first name, last name, address, country code, mobile number of at
    /// most 10 characters, one e-mail of at most 40 characters, notes), each failing rule with its message.
    /// </summary>
    public sealed class ProfileDTOValidatorTests
    {
        private readonly ProfileDTOValidator _validator = new();

        /// <summary>
        /// A valid profile.
        /// </summary>
        private static ProfileDTO Valid()
        {
            return new ProfileDTO { FirstName = "Alex", LastName = "P", Address = "Street", CountryCode = "91", ContactNo = "98765", EmailId = "alex@example.org", Notes = "n" };
        }

        [Fact]
        public void Validate_ValidInput_HasNoErrors()
        {
            Assert.True(_validator.Validate(Valid()).IsValid);
        }

        [Fact]
        public void Validate_EachBrokenRule_GivesItsMessage()
        {
            var cases = new List<(Action<ProfileDTO> Break, string Message)>
            {
                (input => input.FirstName = string.Empty, UserManagementMessages.FirstNameRequired),
                (input => input.FirstName = new string('a', UserLimits.FirstNameMaxLength + 1), UserManagementMessages.FirstNameTooLong),
                (input => input.LastName = new string('a', UserLimits.LastNameMaxLength + 1), UserManagementMessages.LastNameTooLong),
                (input => input.Address = new string('a', UserLimits.AddressMaxLength + 1), UserManagementMessages.AddressTooLong),
                (input => input.CountryCode = "9100", UserManagementMessages.CountryCodeTooLong),
                (input => input.ContactNo = string.Empty, UserManagementMessages.ContactNoRequired),
                (input => input.ContactNo = "98765432100", UserManagementMessages.ContactNoTooLong),
                (input => input.EmailId = string.Empty, UserManagementMessages.EmailRequired),
                (input => input.EmailId = new string('a', UserLimits.ProfileEmailMaxLength) + "@x.org", UserManagementMessages.ProfileEmailTooLong),
                (input => input.EmailId = "a@x.org,b@x.org", UserManagementMessages.EmailInvalid),
                (input => input.Notes = new string('a', UserLimits.NotesMaxLength + 1), UserManagementMessages.NotesTooLong),
            };
            foreach (var (breakRule, message) in cases)
            {
                var input = Valid();
                breakRule(input);
                Assert.Equal(message, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
            }
        }
    }
}
