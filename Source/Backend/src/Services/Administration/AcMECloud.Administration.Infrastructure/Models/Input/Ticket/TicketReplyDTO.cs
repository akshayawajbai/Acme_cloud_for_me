namespace AcMECloud.Administration.Infrastructure.Models.Input.Ticket
{
    /// <summary>
    /// The body of Ticket/SaveReply: the ticket replied to (TicketId) and the reply's text. The subject is not sent: it is the reply prefix and the
    /// ticket's subject, set on the server as the legacy page locked it.
    /// </summary>
    public class TicketReplyDTO: TicketIdDTO
    {
        /// <summary>
        /// Gets or sets the reply text (trouble_ticket.DESCRIPTION, at most 1000 characters), stored as plain text.
        /// </summary>
        public string? Description { get; set; }
    }
}
