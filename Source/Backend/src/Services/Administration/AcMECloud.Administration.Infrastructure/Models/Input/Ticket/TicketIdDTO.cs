namespace AcMECloud.Administration.Infrastructure.Models.Input.Ticket
{
    /// <summary>
    /// The identifier of one ticket or reply: the query of Ticket/GetTicketById and Ticket/DeleteTicket, and the base of the other Ticket inputs.
    /// </summary>
    public class TicketIdDTO
    {
        /// <summary>
        /// Gets or sets trouble_ticket.TICKET_ID.
        /// </summary>
        public int TicketId { get; set; }
    }
}
