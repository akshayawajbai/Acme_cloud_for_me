namespace AcMECloud.Utilities.Infrastructure.Repositories.Utilities
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of IUtilitiesRepository for the Utilities microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class UtilitiesRepository: IUtilitiesRepository
    {
    }
}
