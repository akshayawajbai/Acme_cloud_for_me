namespace AcMECloud.Tickets.Infrastructure.Repositories.Tickets
{
    /// <summary>
    /// Dapper (MySQL, AcmeCloud_SDB) implementation of ITicketsRepository for the Tickets microservice.
    /// Infrastructure Responsibility:
    /// - Runs QueryText / StoredProcedure through IDapperHandler with the names of Params; inject IDapperHandler on the one-line constructor when the first method is added.
    /// </summary>
    public class TicketsRepository: ITicketsRepository
    {
    }
}
