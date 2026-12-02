namespace AcMECloud.Assets.Infrastructure.Repositories.Assets
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of IAssetsRepository for the Assets microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class AssetsRepository: IAssetsRepository
    {
    }
}
