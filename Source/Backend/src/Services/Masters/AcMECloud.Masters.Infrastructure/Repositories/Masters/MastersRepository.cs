namespace AcMECloud.Masters.Infrastructure.Repositories.Masters
{
    /// <summary>
    /// Dapper (MySQL, admin_portal) implementation of IMastersRepository for the Masters microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class MastersRepository: IMastersRepository
    {
    }
}
