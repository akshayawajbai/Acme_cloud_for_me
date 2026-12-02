namespace AcMECloud.Administration.Infrastructure.Models.Input.Ticket
{
    /// <summary>
    /// The body of Ticket/UpdateTicketStatus: the ticket and its new status (2 Completed, 3 In Progress, 4 Clarification; the legacy buttons).
    /// </summary>
    public class TicketStatusDTO: TicketIdDTO
    {
        /// <summary>
        /// Gets or sets the new trouble_ticket.STATUS.
        /// </summary>
        public int Status { get; set; }
    }
}
