namespace AcMECloud.Common.Infrastructure.Repositories.Common
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of ICommonRepository for the Common microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class CommonRepository: ICommonRepository
    {
    }
}
