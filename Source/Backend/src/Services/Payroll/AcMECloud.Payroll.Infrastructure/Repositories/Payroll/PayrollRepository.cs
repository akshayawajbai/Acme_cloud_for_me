namespace AcMECloud.Payroll.Infrastructure.Repositories.Payroll
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of IPayrollRepository for the Payroll microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class PayrollRepository: IPayrollRepository
    {
    }
}
