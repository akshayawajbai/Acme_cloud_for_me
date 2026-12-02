namespace AcMECloud.Administration.Infrastructure.Models.Output.Ticket
{
    /// <summary>
    /// The columns every trouble_ticket post result shares (a ticket or a reply): the base of TicketReplyResult (the thread) and TicketStateResult
    /// (the write rules), backend-api-standards 0.26.
    /// </summary>
    public class TicketPostResult
    {
        /// <summary>Gets or sets trouble_ticket.TICKET_ID.</summary>
        public int TicketId { get; set; }

        /// <summary>Gets or sets trouble_ticket.REPLIED_TICKET_ID (0 for a ticket).</summary>
        public int RepliedTicketId { get; set; }

        /// <summary>Gets or sets trouble_ticket.SUBJECT.</summary>
        public string? Subject { get; set; }

        /// <summary>Gets or sets trouble_ticket.POSTED_BY (the poster's user_info.USER_ID).</summary>
        public int PostedBy { get; set; }
    }
}
