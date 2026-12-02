namespace AcMECloud.Tools.Infrastructure.Repositories.Tools
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of IToolsRepository for the Tools microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class ToolsRepository: IToolsRepository
    {
    }
}
