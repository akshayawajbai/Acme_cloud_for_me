namespace AcMECloud.Core
{
    /// <summary>
    /// Issues the HMAC-SHA256 signed JWT access tokens of AcMECloud from the shared <see cref="JWTSetting"/> section, so that a token is accepted
    /// by the validation that <see cref="CommonServiceExtension.AddAuthenticationSetup"/> configures in every service. The claims are the
    /// names of <c>Constant.SessionField</c>, which <see cref="UserContextData.FromClaims"/> reads back. Registered by the Auth API host only.
    /// </summary>
    /// <param name="options">The JWTSetting section (issuer, audience, signing key, lifetime in minutes).</param>
    /// <param name="timeProvider">The clock the issue and expiry times are taken from.</param>
    public class JwtTokenGenerator(IOptions<JWTSetting> options, TimeProvider timeProvider): IAccessTokenGenerator
    {
        /// <summary>
        /// Creates a signed access token for a signed-in user.
        /// </summary>
        /// <remarks>
        /// Purpose: The one place where AcMECloud tokens are made (the sign-in on the existing admin_portal portal users, phase Admin 01).
        /// Business Logic: Writes the claims UserId, UserName, Email, FirstName, LastName, RoleId, HeadOfficeCode and BranchCode (SessionField) and a unique jti; the issuer and
        /// the audience only when they are configured (the validation skips them otherwise); valid from now for JWTSetting:AccessTokenMinutes.
        /// The key is the same ASCII text the validation uses. No password or other secret is ever written into the token.
        /// Response Details: The compact token and its UTC expiry.
        /// </remarks>
        /// <param name="user">The signed-in user and the role the session is for.</param>
        /// <returns>The token and the UTC time it expires.</returns>
        /// <exception cref="InvalidOperationException">JWTSetting:SecurityKey is not configured.</exception>
        public AccessToken CreateAccessToken(UserDetails user)
        {
            ArgumentNullException.ThrowIfNull(user);

            var settings = options.Value;
            if (string.IsNullOrWhiteSpace(settings.SecurityKey))
            {
                throw new InvalidOperationException(ExceptionMessages.JwtSettingMissing);
            }

            var issuedAt = timeProvider.GetUtcNow().UtcDateTime;
            var expiresAt = issuedAt.AddMinutes(settings.AccessTokenMinutes);
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = string.IsNullOrWhiteSpace(settings.Issuer) ? null : settings.Issuer,
                Audience = string.IsNullOrWhiteSpace(settings.Audience) ? null : settings.Audience,
                IssuedAt = issuedAt,
                NotBefore = issuedAt,
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(settings.SecurityKey)), SecurityAlgorithms.HmacSha256),
                Claims = new Dictionary<string, object>
                {
                    [SessionField.UserId] = user.UserId.ToString(CultureInfo.InvariantCulture),
                    [SessionField.UserName] = user.UserName,
                    [SessionField.Email] = user.Email,
                    [SessionField.FirstName] = user.FirstName,
                    [SessionField.LastName] = user.LastName,
                    [SessionField.RoleId] = user.RoleId.ToString(CultureInfo.InvariantCulture),
                    [SessionField.HeadOfficeCode] = user.HeadOfficeCode,
                    [SessionField.BranchCode] = user.BranchCode,
                    [SessionField.Portal] = user.Portal,
                    [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
                }
            };

            return new AccessToken { Token = new JsonWebTokenHandler().CreateToken(descriptor), ExpiresAt = expiresAt };
        }
    }
}
