namespace AcMECloud.Administration.Infrastructure.Models.Input.Ticket
{
    /// <summary>
    /// The columns of one trouble_ticket row the existing insert and update write (QueryText.TicketAdd, TicketUpdate), filled by the service:
    /// the poster and the codes come from the signed-in user, the dates are the time of the save, as in the legacy page; never from the request.
    /// </summary>
    public class TicketSaveDTO: TicketIdDTO
    {
        /// <summary>Gets or sets trouble_ticket.REPLIED_TICKET_ID (0 for a ticket).</summary>
        public int RepliedTicketId { get; set; }

        /// <summary>Gets or sets trouble_ticket.HEAD_OFFICE_CODE (the poster's user_info.HEAD_OFFICE_CODE).</summary>
        public string HeadOfficeCode { get; set; } = string.Empty;

        /// <summary>Gets or sets trouble_ticket.BRANCH_OFFICE_CODE (the poster's user_info.BRANCH_CODE).</summary>
        public string BranchOfficeCode { get; set; } = string.Empty;

        /// <summary>Gets or sets trouble_ticket.SUBJECT.</summary>
        public string Subject { get; set; } = string.Empty;

        /// <summary>Gets or sets trouble_ticket.DESCRIPTION.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Gets or sets trouble_ticket.PRIORITY.</summary>
        public int Priority { get; set; }

        /// <summary>Gets or sets trouble_ticket.POSTED_DATE and COMPLETED_DATE (the legacy page wrote the time of the save into both).</summary>
        public DateTime PostedDate { get; set; }

        /// <summary>Gets or sets trouble_ticket.POSTED_BY (the poster's user_info.USER_ID).</summary>
        public int PostedBy { get; set; }

        /// <summary>Gets or sets trouble_ticket.USER_NAME (the poster's user_info.USER_NAME).</summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>Gets or sets trouble_ticket.STATUS (written by the insert only; 0 on a reply, as the legacy page left it).</summary>
        public int Status { get; set; }
    }
}
