namespace AcMECloud.Reports.Infrastructure.Repositories.Reports
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of IReportsRepository for the Reports microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class ReportsRepository: IReportsRepository
    {
    }
}
