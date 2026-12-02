namespace AcMECloud.Unified
{
    /// <summary>
    /// Shared constants used across the solution: route templates, configuration names, Swagger metadata and JWT claim names.
    /// </summary>
    public static class Constant
    {
        /// <summary>
        /// Content type values used in API attributes.
        /// </summary>
        public static class InputType
        {
            public const string ApplicationJson = "application/json";
        }

        /// <summary>
        /// Route template and versioning values for API controllers.
        /// </summary>
        public static class ApiRouteConstants
        {
            public const string APIController = "api/v1/[controller]/[action]";
            public const string VersionV1 = "1";
        }

        /// <summary>
        /// Names of the connection strings in configuration.
        /// </summary>
        public static class DBConnectionName
        {
            public const string ConnString = "ConnString";
            public const string AuditLogDB = "AuditLogDB";
        }

        /// <summary>
        /// Paging defaults and limits shared by every server-side list: the query, its validator and the frontend page sizes use these values.
        /// </summary>
        public static class Paging
        {
            public const int DefaultPageNumber = 1;
            public const int DefaultPageSize = 10;
            public const int MinPageSize = 1;
            public const int MaxPageSize = 100;
            public const int MaxSearchLength = 100;
            public const int MaxSortByLength = 50;

            /// <summary>A sort column name: letters, digits and underscores, starting with a letter. The name is matched against a whitelist in the procedure, never put into SQL text.</summary>
            public const string SortByPattern = "^[A-Za-z][A-Za-z0-9_]*$";
        }

        /// <summary>
        /// Names of the configuration sections shared by the hosts.
        /// </summary>
        public static class ConfigSection
        {
            public const string JWTSetting = "JWTSetting";
            public const string Cors = "Cors";
            public const string Gateway = "Gateway";
        }

        /// <summary>
        /// Names of the CORS policies.
        /// </summary>
        public static class CorsPolicy
        {
            public const string AllowSpecificOrigins = "AllowSpecificOrigins";
        }

        /// <summary>
        /// Metadata shown on each generated Swagger document.
        /// </summary>
        public static class SwaggerDocs
        {
            public const string Description = "The {0} API enables applications to securely read and write data through a RESTful interface.";
            public const string ContactName = "AcMECloud";
            public const string Version = "v1";
        }

        /// <summary>
        /// Names of the Swagger documents (API groups) used in ApiExplorerSettings group names; one per microservice.
        /// </summary>
        public static class SwaggerModuleDoc
        {
            /// <summary>Path on every API host that lists the names of its Swagger documents; the gateway reads it.</summary>
            public const string DocListPath = "/swagger/docs.json";
            public const string Auth = "Auth";
            public const string Masters = "Masters";
            public const string Finance = "Finance";
            public const string Investments = "Investments";
            public const string Budget = "Budget";
            public const string Assets = "Assets";
            public const string Payroll = "Payroll";
            public const string Reports = "Reports";
            public const string Utilities = "Utilities";
            public const string Office = "Office";
            public const string Migration = "Migration";
            public const string Tools = "Tools";
            public const string Tickets = "Tickets";
            public const string Administration = "Administration";
            public const string Common = "Common";
            public const string Mapping = "Mapping";
        }

        /// <summary>
        /// Names used for the Serilog log files (serilogs/{name}_.log) and the audit-database tables of each host.
        /// </summary>
        public static class LogName
        {
            public const string Gateway = "Gateway";
            public const string Auth = "Auth";
            public const string Masters = "Masters";
            public const string Finance = "Finance";
            public const string Investments = "Investments";
            public const string Budget = "Budget";
            public const string Assets = "Assets";
            public const string Payroll = "Payroll";
            public const string Reports = "Reports";
            public const string Utilities = "Utilities";
            public const string Office = "Office";
            public const string Migration = "Migration";
            public const string Tools = "Tools";
            public const string Tickets = "Tickets";
            public const string Administration = "Administration";
            public const string Common = "Common";
            public const string Mapping = "Mapping";
        }

        /// <summary>
        /// Names of the Serilog event properties that the audit-log tables read. The code that pushes a property
        /// (BaseController, LoggingContextMiddleware) and the code that maps it to a column or filter (SerilogExtension)
        /// both use these names, so they cannot drift apart.
        /// </summary>
        public static class LogProperty
        {
            public const string UserId = "UserId";
            public const string ControllerName = "ControllerName";
            public const string ActionName = "ActionName";
            public const string ChangeData = "ChangeData";
            public const string AuditMessage = "AuditMessage";

            /// <summary>User id written for a request that has no signed-in user.</summary>
            public const string AnonymousUser = "Anonymous";
        }

        /// <summary>
        /// Column names of the MySQL audit and log tables (AcmeCloud_AuditLog) that hold a LogProperty value: snake_case, lower case.
        /// SerilogExtension maps each LogProperty member to its column here.
        /// </summary>
        public static class LogColumn
        {
            /// <summary>Column of LogProperty.UserId.</summary>
            public const string UserId = "user_id";

            /// <summary>Column of LogProperty.ControllerName.</summary>
            public const string ControllerName = "controller_name";

            /// <summary>Column of LogProperty.ActionName.</summary>
            public const string ActionName = "action_name";

            /// <summary>Column of LogProperty.ChangeData.</summary>
            public const string ChangeData = "change_data";
        }

        /// <summary>
        /// Text used when describing the JWT bearer security scheme in Swagger.
        /// </summary>
        public static class JWTDocs
        {
            public const string Description = "JWT Authorization header using the Bearer scheme";
            public const string Bearer = "Bearer";
            public const string Authorization = "Authorization";
        }

        /// <summary>
        /// Names of the claims stored in the JWT access token.
        /// </summary>
        public static class SessionField
        {
            public const string UserId = "UserId";
            public const string UserName = "UserName";
            public const string Email = "Email";
            public const string FirstName = "FirstName";
            public const string LastName = "LastName";
            public const string RoleId = "RoleId";
            /// <summary>The claim of the user's head office code (user_info.HEAD_OFFICE_CODE), ADR-018.</summary>
            public const string HeadOfficeCode = "HeadOfficeCode";

            /// <summary>The claim of the user's branch code (user_info.BRANCH_CODE), ADR-018.</summary>
            public const string BranchCode = "BranchCode";

            /// <summary>The claim of the portal the session was issued for (one of <see cref="PortalName"/>), written only by Auth after the sign-in (ADR-021).</summary>
            public const string Portal = "Portal";
        }

        /// <summary>
        /// The portals of AcMECloud (ADR-002, ADR-021): the value of the Portal claim and of the one-time code exchange.
        /// </summary>
        public static class PortalName
        {
            /// <summary>The admin portal (the legacy site-admin portal, admin_portal users).</summary>
            public const string Admin = "Admin";

            /// <summary>The head-office portal (users of a head-office database, without a branch code).</summary>
            public const string HeadOffice = "HeadOffice";

            /// <summary>The branch-office portal (users of a head-office database with a branch code).</summary>
            public const string BranchOffice = "BranchOffice";

            /// <summary>Every portal, in the order above.</summary>
            public static readonly IReadOnlyList<string> All = [Admin, HeadOffice, BranchOffice];
        }
    }
}
