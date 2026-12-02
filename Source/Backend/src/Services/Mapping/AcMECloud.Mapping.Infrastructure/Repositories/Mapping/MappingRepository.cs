namespace AcMECloud.Mapping.Infrastructure.Repositories.Mapping
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of IMappingRepository for the Mapping microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class MappingRepository: IMappingRepository
    {
    }
}
