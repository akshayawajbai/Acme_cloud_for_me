namespace AcMECloud.Core.Tests
{
    /// <summary>
    /// Tests for <see cref="JwtTokenGenerator"/>: a token it issues is accepted by the validation that AddAuthenticationSetup configures in every
    /// service, carries the SessionField claims that <see cref="UserContextData.FromClaims"/> reads back, and lasts JWTSetting:AccessTokenMinutes.
    /// </summary>
    public sealed class JwtTokenGeneratorTests
    {
        private const string Issuer = "AcMECloud";
        private const string Audience = "AcMECloud.Clients";

        private static readonly UserDetails _user = new() { UserId = 900003, UserName = "branch@acmecloud.demo", Email = "branch@acmecloud.demo", FirstName = "Demo", LastName = "Branch Manager", RoleId = 30, RoleName = "Branch Manager", HeadOfficeCode = "sdbinm", BranchCode = "BR001", Portal = "HeadOffice", IsActive = true };

        /// <summary>
        /// Builds the services of a host: the JWT validation from AddAuthenticationSetup and the generator on the same settings.
        /// </summary>
        private static ServiceProvider BuildProvider(string key, int? accessTokenMinutes = null)
        {
            var values = new Dictionary<string, string?>
            {
                ["JWTSetting:SecurityKey"] = key,
                ["JWTSetting:Issuer"] = Issuer,
                ["JWTSetting:Audience"] = Audience
            };
            if (accessTokenMinutes.HasValue)
            {
                values["JWTSetting:AccessTokenMinutes"] = accessTokenMinutes.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton(TimeProvider.System);
            services.AddAuthenticationSetup(new ConfigurationBuilder().AddInMemoryCollection(values).Build());
            services.AddSingleton<IAccessTokenGenerator, JwtTokenGenerator>();
            return services.BuildServiceProvider();
        }

        /// <summary>
        /// Validates a token with the bearer options of the provider.
        /// </summary>
        private static Task<TokenValidationResult> ValidateAsync(ServiceProvider provider, string token)
        {
            var options = provider.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>().Get(JwtBearerDefaults.AuthenticationScheme);
            return new JsonWebTokenHandler().ValidateTokenAsync(token, options.TokenValidationParameters);
        }

        [Fact]
        public async Task CreateAccessToken_Token_IsAcceptedByTheServiceValidation()
        {
            using var provider = BuildProvider(TokenFactory.ValidKey);

            var token = provider.GetRequiredService<IAccessTokenGenerator>().CreateAccessToken(_user);
            var result = await ValidateAsync(provider, token.Token);

            Assert.True(result.IsValid);
        }

        [Fact]
        public async Task CreateAccessToken_Claims_FillUserContextData()
        {
            using var provider = BuildProvider(TokenFactory.ValidKey);

            var token = provider.GetRequiredService<IAccessTokenGenerator>().CreateAccessToken(_user);
            var result = await ValidateAsync(provider, token.Token);
            var context = UserContextData.FromClaims(new ClaimsPrincipal(result.ClaimsIdentity));

            Assert.Equal(900003, context.UserId);
            Assert.Equal(30, context.RoleId);
            var details = Assert.Single(context.UserDetails);
            Assert.Equal("branch@acmecloud.demo", details.UserName);
            Assert.Equal("branch@acmecloud.demo", details.Email);
            Assert.Equal("Demo", details.FirstName);
            Assert.Equal("Branch Manager", details.LastName);
            Assert.Equal("sdbinm", details.HeadOfficeCode);
            Assert.Equal("BR001", details.BranchCode);
            Assert.Equal("HeadOffice", details.Portal);
            Assert.Equal("HeadOffice", context.Portal);
            Assert.Equal("sdbinm", context.HeadOfficeCode);
        }

        [Fact]
        public void CreateAccessToken_Expiry_IsTheConfiguredMinutesFromNow()
        {
            using var provider = BuildProvider(TokenFactory.ValidKey, accessTokenMinutes: 30);
            var before = DateTime.UtcNow;

            var token = provider.GetRequiredService<IAccessTokenGenerator>().CreateAccessToken(_user);

            Assert.InRange(token.ExpiresAt, before.AddMinutes(30).AddSeconds(-1), DateTime.UtcNow.AddMinutes(30).AddSeconds(1));
            Assert.Equal(token.ExpiresAt.ToUniversalTime().Ticks / TimeSpan.TicksPerSecond, new JsonWebToken(token.Token).ValidTo.Ticks / TimeSpan.TicksPerSecond);
        }

        [Fact]
        public async Task CreateAccessToken_TokenOfAnotherKey_IsRejected()
        {
            using var issuing = BuildProvider(TokenFactory.OtherKey);
            using var validating = BuildProvider(TokenFactory.ValidKey);

            var token = issuing.GetRequiredService<IAccessTokenGenerator>().CreateAccessToken(_user);
            var result = await ValidateAsync(validating, token.Token);

            Assert.False(result.IsValid);
        }

        [Fact]
        public void CreateAccessToken_NullUser_ThrowsArgumentNullException()
        {
            using var provider = BuildProvider(TokenFactory.ValidKey);

            Assert.Throws<ArgumentNullException>(() => provider.GetRequiredService<IAccessTokenGenerator>().CreateAccessToken(null!));
        }

        [Fact]
        public void CreateAccessToken_NoKey_ThrowsInvalidOperationException()
        {
            var generator = new JwtTokenGenerator(Options.Create(new JWTSetting()), TimeProvider.System);

            Assert.Throws<InvalidOperationException>(() => generator.CreateAccessToken(_user));
        }
    }
}
