namespace AcMECloud.Auth.Infrastructure.Repositories.Authentication
{
    /// <summary>
    /// Resolves a head office per request (ADR-020) from admin_portal.head_office: the existing HeadOffice.FetchByCode (name and STATUS) and
    /// HeadOffice.FetchDatabase without its credential columns (DB_NAME), then the head-office database handler from the HeadOfficeDatabase
    /// settings. Nothing is cached between requests or held for a "current" head office, and there is no fallback to admin_portal.
    /// </summary>
    /// <param name="portalHandler">The Dapper handler of admin_portal (ConnectionStrings:ConnString of the Auth API).</param>
    /// <param name="handlerFactory">Makes the Dapper handler of a head-office database.</param>
    public class HeadOfficeSignInSourceFactory(IDapperHandler portalHandler, IHeadOfficeDapperHandlerFactory handlerFactory): IHeadOfficeSignInSourceFactory
    {
        #region GET Methods

        /// <summary>
        /// Resolves a head office by its code.
        /// </summary>
        /// <remarks>
        /// Business Logic: The code is lower-cased (the legacy stores it so). NotFound when admin_portal.head_office has no such code; NotActivated
        /// when its STATUS is not HeadOfficeStatus.Activated (an intentional improvement: the legacy signs in any registered head office);
        /// NotAvailable when its DB_NAME is empty or the database handler cannot be made (settings not configured, a DB_NAME that is not a plain
        /// MySQL name); otherwise Ready with a HeadOfficeSignInUserSource on that database. head_office.HOST_NAME, USERNAME and PASSWORD are never read.
        /// Repository Interaction: QueryText.HeadOfficeFetchByCode, QueryText.HeadOfficeFetchDatabase (admin_portal); IHeadOfficeDapperHandlerFactory.Create.
        /// </remarks>
        /// <param name="headOfficeCode">The head-office code.</param>
        /// <returns>The outcome; with the name and the user source when Ready.</returns>
        public async Task<HeadOfficeSourceResult> ForHeadOfficeAsync(string headOfficeCode)
        {
            ArgumentNullException.ThrowIfNull(headOfficeCode);
            string code = headOfficeCode.ToLowerInvariant();
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.HeadOfficeCode, code, DbType.String, size: SsoColumnLengths.HeadOfficeCode);
            var headOffice = await portalHandler.QueryFirstOrDefaultAsync<HeadOfficeResult>(QueryText.HeadOfficeFetchByCode, parameters);
            if (headOffice is null)
            {
                return new HeadOfficeSourceResult { State = HeadOfficeSourceState.NotFound, HeadOfficeCode = code };
            }

            if (headOffice.Status != (int)HeadOfficeStatus.Activated)
            {
                return new HeadOfficeSourceResult { State = HeadOfficeSourceState.NotActivated, HeadOfficeCode = code, HeadOfficeName = headOffice.HeadOfficeName ?? string.Empty };
            }

            var database = await portalHandler.QueryFirstOrDefaultAsync<HeadOfficeDatabaseResult>(QueryText.HeadOfficeFetchDatabase, parameters);
            var headOfficeHandler = string.IsNullOrWhiteSpace(database?.DbName) ? null : handlerFactory.Create(database.DbName);
            return headOfficeHandler is null
                ? new HeadOfficeSourceResult { State = HeadOfficeSourceState.NotAvailable, HeadOfficeCode = code, HeadOfficeName = headOffice.HeadOfficeName ?? string.Empty }
                : new HeadOfficeSourceResult { State = HeadOfficeSourceState.Ready, HeadOfficeCode = code, HeadOfficeName = headOffice.HeadOfficeName ?? string.Empty, Source = new HeadOfficeSignInUserSource(headOfficeHandler, portalHandler, code) };
        }

        #endregion GET Methods
    }
}
