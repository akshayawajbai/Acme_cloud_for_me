namespace AcMECloud.Investments.Infrastructure.Repositories.Investments
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of IInvestmentsRepository for the Investments microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class InvestmentsRepository: IInvestmentsRepository
    {
    }
}
