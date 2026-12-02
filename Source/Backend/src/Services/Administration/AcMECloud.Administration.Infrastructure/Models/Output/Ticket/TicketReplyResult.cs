namespace AcMECloud.Administration.Infrastructure.Models.Output.Ticket
{
    /// <summary>
    /// One post of a ticket thread (QueryText.TicketFetchRepliesOfTickets): a reply, and the base of a ticket (TicketResult). The texts are
    /// returned as stored; the page shows them as text, never as HTML (phase document: the legacy stored XSS).
    /// </summary>
    public class TicketReplyResult: TicketPostResult
    {
        /// <summary>Gets or sets trouble_ticket.DESCRIPTION.</summary>
        public string? Description { get; set; }

        /// <summary>Gets or sets trouble_ticket.USER_NAME (the poster's user name).</summary>
        public string? UserName { get; set; }

        /// <summary>Gets or sets trouble_ticket.POSTED_DATE in the legacy format (DATE_FORMAT '%b %d %Y %h:%i %p').</summary>
        public string? PostedOn { get; set; }
    }
}
