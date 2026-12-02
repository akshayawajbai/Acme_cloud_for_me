namespace AcMECloud.Migration.Infrastructure.Repositories.Migration
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of IMigrationRepository for the Migration microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class MigrationRepository: IMigrationRepository
    {
    }
}
