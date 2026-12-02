namespace AcMECloud.Office.Infrastructure.Repositories.Office
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of IOfficeRepository for the Office microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class OfficeRepository: IOfficeRepository
    {
    }
}
