namespace AcMECloud.Auth.API.Tests.Validators.User
{
    /// <summary>
    /// Tests for <see cref="UserBaseDTOValidator"/>: the legacy user form rules (first name, last name, role, address, country code, mobile number
    /// of exactly 10 characters, e-mail list, notes), each failing rule with its message.
    /// </summary>
    public sealed class UserBaseDTOValidatorTests
    {
        private readonly UserBaseDTOValidator _validator = new();

        /// <summary>
        /// A valid form.
        /// </summary>
        private static UserBaseDTO Valid()
        {
            return new UserBaseDTO { FirstName = "Carl", LastName = "Doe", RoleId = 11, Address = "Street 1", CountryCode = "91", ContactNo = "9876543210", EmailId = "carl@example.org,boss@example.org", Notes = "n" };
        }

        [Fact]
        public void Validate_ValidInput_HasNoErrors()
        {
            Assert.True(_validator.Validate(Valid()).IsValid);
        }

        [Fact]
        public void Validate_OptionalFieldsMissing_HasNoErrors()
        {
            var input = Valid();
            input.LastName = null;
            input.Address = null;
            input.CountryCode = null;
            input.Notes = null;
            Assert.True(_validator.Validate(input).IsValid);
        }

        [Fact]
        public void Validate_EachBrokenRule_GivesItsMessage()
        {
            var cases = new List<(Action<UserBaseDTO> Break, string Message)>
            {
                (input => input.FirstName = string.Empty, UserManagementMessages.FirstNameRequired),
                (input => input.FirstName = new string('a', UserLimits.FirstNameMaxLength + 1), UserManagementMessages.FirstNameTooLong),
                (input => input.LastName = new string('a', UserLimits.LastNameMaxLength + 1), UserManagementMessages.LastNameTooLong),
                (input => input.RoleId = 0, UserManagementMessages.RoleRequired),
                (input => input.Address = new string('a', UserLimits.AddressMaxLength + 1), UserManagementMessages.AddressTooLong),
                (input => input.CountryCode = "9100", UserManagementMessages.CountryCodeTooLong),
                (input => input.ContactNo = string.Empty, UserManagementMessages.ContactNoRequired),
                (input => input.ContactNo = "987654321", UserManagementMessages.ContactNoLength),
                (input => input.ContactNo = "98765432100", UserManagementMessages.ContactNoLength),
                (input => input.EmailId = string.Empty, UserManagementMessages.EmailRequired),
                (input => input.EmailId = new string('a', UserLimits.EmailMaxLength + 1), UserManagementMessages.EmailTooLong),
                (input => input.EmailId = "not-an-email", UserManagementMessages.EmailInvalid),
                (input => input.Notes = new string('a', UserLimits.NotesMaxLength + 1), UserManagementMessages.NotesTooLong),
            };
            foreach (var (breakRule, message) in cases)
            {
                var input = Valid();
                breakRule(input);
                Assert.Equal(message, Assert.Single(_validator.Validate(input).Errors).ErrorMessage);
            }
        }

        [Fact]
        public void Validate_LongNestedEmailText_AnswersQuickly()
        {
            var input = Valid();
            input.EmailId = new string('a', UserLimits.EmailMaxLength - 1) + "!";
            var started = DateTime.UtcNow;
            Assert.False(_validator.Validate(input).IsValid);
            Assert.True(DateTime.UtcNow - started < TimeSpan.FromSeconds(1));
        }
    }
}
