namespace AcMECloud.Administration.Infrastructure.Models.Output.Ticket
{
    /// <summary>
    /// The state of one ticket or reply the write rules read before a reply, a status change, an edit or a delete (QueryText.TicketFetchState).
    /// </summary>
    public class TicketStateResult: TicketPostResult
    {
        /// <summary>Gets or sets trouble_ticket.PRIORITY.</summary>
        public int Priority { get; set; }

        /// <summary>Gets or sets trouble_ticket.STATUS of the row (0 on a reply).</summary>
        public int Status { get; set; }

        /// <summary>Gets or sets the status of the ticket the row belongs to (its own for a ticket, the ticket's for a reply).</summary>
        public int TicketStatus { get; set; }
    }
}
