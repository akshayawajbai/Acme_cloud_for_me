namespace AcMECloud.Auth.API
{
    /// <summary>
    /// Dependency injection registrations for the Auth API host.
    /// </summary>
    public static class ServiceExtension
    {
        /// <summary>
        /// Registers the EF Core context (AcMECloudSsoDbContext, MySQL), the Dapper handler, repositories, services and validators used by the Auth API,
        /// and the sign-in of phase Admin 01: the portal users of admin_portal (PortalSignInUserSource), the existing system's password
        /// encryption (LegacyPassword settings), the one-time SSO codes, the forgot-password codes and the JWT issuer.
        /// </summary>
        /// <param name="services">The service collection to register into.</param>
        /// <param name="configuration">Application configuration (connection string, mail, file and LegacyPassword settings).</param>
        /// <returns>The same service collection for chaining.</returns>
        public static IServiceCollection AddDIServicesSetup(this IServiceCollection services, IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            // EF Core on MySQL: the database-first context of admin_portal (ADR-010) on ConnectionStrings:ConnString; its entities come from tools/scaffold-db.ps1
            services.AddDbContext<AcMECloudSsoDbContext>(options =>
                options.UseMySQL(configuration.GetConnectionString(DBConnectionName.ConnString) ?? throw new InvalidOperationException(ExceptionMessages.ConnectionStringMissing.Replace("{0}", DBConnectionName.ConnString, StringComparison.Ordinal))));

            // MySQL through Dapper: QueryText.cs (SQL text), StoredProcedure.cs (procedure names) and Params.cs (parameter names) of the Infrastructure project
            services.AddScoped<IDapperHandler, DapperHandler>();

            // Infrastructure
            services.AddScoped<ISignInUserSource, PortalSignInUserSource>();

            // Head-office sign-in (phase HeadOffice 01, ADR-020): the head office of admin_portal.head_office resolved per request, its own
            // database reached with the HeadOfficeDatabase account (user secrets or environment, never head_office.PASSWORD), no fallback
            services.Configure<HeadOfficeDatabaseSetting>(configuration.GetSection(HeadOfficeDatabaseSetting.SectionName));
            services.AddScoped<IHeadOfficeDapperHandlerFactory, HeadOfficeDapperHandlerFactory>();
            services.AddScoped<IHeadOfficeSignInSourceFactory, HeadOfficeSignInSourceFactory>();

            // Users, roles, rights and profile of phase Admin 02 (the existing user, role and rights queries of admin_portal)
            services.AddScoped<IAccessRightRepository, AccessRightRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IUserRightsRepository, UserRightsRepository>();

            // Sign-in: the existing system's password encryption (LegacyPassword:Salt and InitVector from user secrets or the environment), the one-time SSO codes
            // and forgot-password codes (process memory, one Auth instance) and the JWT issuer (JWTSetting, configured by AddAuthenticationSetup)
            services.Configure<LegacyPasswordSetting>(configuration.GetSection(LegacyPasswordSetting.SectionName));
            services.AddSingleton<ILegacyPasswordCipher, LegacyPasswordCipher>();
            services.AddMemoryCache();
            services.TryAddSingleton(TimeProvider.System);
            services.AddSingleton<ISsoCodeStore, MemorySsoCodeStore>();
            services.AddSingleton<IResetCodeStore, MemoryResetCodeStore>();
            services.AddSingleton<IAccessTokenGenerator, JwtTokenGenerator>();

            // Application
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IAccessRightService, AccessRightService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IUserRightsService, UserRightsService>();
            services.AddScoped<IProfileService, ProfileService>();

            // FluentValidation - validators run before controller actions
            services.AddValidatorsFromAssembly(typeof(ServiceExtension).Assembly);

            // Mail (SMTPMailConfig): the forgot-password confirmation code and the legacy password reset mail
            services.AddMailServiceSetup(configuration);

            // Uploaded files (ApplicationFilePath:Doc_BasePath)
            services.AddFileHandlerSetup(configuration);

            return services;
        }
    }
}
