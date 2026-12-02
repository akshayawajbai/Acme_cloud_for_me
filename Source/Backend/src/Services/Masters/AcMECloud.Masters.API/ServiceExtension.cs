namespace AcMECloud.Masters.API
{
    /// <summary>
    /// Dependency injection registrations for the Masters API host.
    /// </summary>
    public static class ServiceExtension
    {
        /// <summary>
        /// Registers the EF Core context (AcMECloudSsoDbContext, MySQL: admin_portal), the Dapper handlers, repositories, services and validators used by the Masters API.
        /// </summary>
        /// <param name="services">The service collection to register into.</param>
        /// <param name="configuration">Application configuration (connection string, mail and file settings).</param>
        /// <returns>The same service collection for chaining.</returns>
        public static IServiceCollection AddDIServicesSetup(this IServiceCollection services, IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            // EF Core on MySQL: the database-first context of admin_portal (Auth, Administration and Masters use it) on ConnectionStrings:ConnString; its entities come from tools/scaffold-db.ps1
            services.AddDbContext<AcMECloudSsoDbContext>(options =>
                options.UseMySQL(configuration.GetConnectionString(DBConnectionName.ConnString) ?? throw new InvalidOperationException(ExceptionMessages.ConnectionStringMissing.Replace("{0}", DBConnectionName.ConnString, StringComparison.Ordinal))));

            // MySQL through Dapper: QueryText.cs (SQL text), StoredProcedure.cs (procedure names) and Params.cs (parameter names) of the Infrastructure project
            services.AddScoped<IDapperHandler, DapperHandler>();

            // Infrastructure
            services.AddScoped<IMastersRepository, MastersRepository>();

            // Application
            services.AddScoped<IMastersService, MastersService>();

            // FluentValidation - validators run before controller actions
            services.AddValidatorsFromAssembly(typeof(ServiceExtension).Assembly);

            // Mail (SMTPMailConfig)
            services.AddMailServiceSetup(configuration);

            // Uploaded files (ApplicationFilePath:Doc_BasePath)
            services.AddFileHandlerSetup(configuration);

            return services;
        }
    }
}
