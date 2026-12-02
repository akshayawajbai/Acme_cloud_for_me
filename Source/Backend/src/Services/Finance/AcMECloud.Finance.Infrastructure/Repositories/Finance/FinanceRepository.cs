namespace AcMECloud.Finance.Infrastructure.Repositories.Finance
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of IFinanceRepository for the Finance microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class FinanceRepository: IFinanceRepository
    {
    }
}
