namespace AcMECloud.Administration.Infrastructure.Models.Input.Ticket
{
    /// <summary>
    /// The body of Ticket/UpdateTicket: a ticket or reply the signed-in user posted, with its new subject and text (the legacy edit popup).
    /// </summary>
    public class TicketUpdateDTO: TicketIdDTO
    {
        /// <summary>
        /// Gets or sets trouble_ticket.SUBJECT (at most 250 characters), stored as plain text.
        /// </summary>
        public string? Subject { get; set; }

        /// <summary>
        /// Gets or sets trouble_ticket.DESCRIPTION (at most 1000 characters), stored as plain text.
        /// </summary>
        public string? Description { get; set; }
    }
}
