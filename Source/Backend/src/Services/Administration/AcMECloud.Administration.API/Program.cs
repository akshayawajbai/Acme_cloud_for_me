var builder = AppEnvironment.CreateBuilder(args);

// Serilog: console + daily file (serilogs/), plus the audit database tables when AuditLogDB is reachable
builder.Host.AddSerilogConfiguration(builder.Environment.ContentRootPath, builder.Configuration.GetConnectionString(DBConnectionName.AuditLogDB), LogName.Administration);

builder.Services.AddCommonServicesSetup();
builder.Services.AddFluentValidationSetup();
builder.Services.AddDIServicesSetup(builder.Configuration);
builder.Services.AddSwaggerGenSetup(SwaggerModuleDoc.Administration, typeof(Program).Assembly);
builder.Services.AddAuthenticationSetup(builder.Configuration);

var app = builder.Build();

var swaggerGenOptions = app.Services.GetRequiredService<IOptions<SwaggerGenOptions>>().Value;
app.UseCustomMiddlewareSetup();
app.UseCommonAppSetup(SwaggerModuleDoc.Administration, swaggerGenOptions);
app.MapControllers();
app.MapApiHomeSetup(SwaggerModuleDoc.Administration, swaggerGenOptions);

app.Run();
