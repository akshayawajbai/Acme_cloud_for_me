namespace AcMECloud.Budget.Infrastructure.Repositories.Budget
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of IBudgetRepository for the Budget microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class BudgetRepository: IBudgetRepository
    {
    }
}
