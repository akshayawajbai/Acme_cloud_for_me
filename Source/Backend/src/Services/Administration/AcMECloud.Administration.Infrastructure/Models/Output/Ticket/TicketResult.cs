namespace AcMECloud.Administration.Infrastructure.Models.Output.Ticket
{
    /// <summary>
    /// One ticket of the list and of the details page (QueryText.TicketFetchPage, TicketFetchById), with its replies read in one query for the
    /// whole page (D-07.5).
    /// </summary>
    public class TicketResult: TicketReplyResult
    {
        /// <summary>Gets or sets trouble_ticket.HEAD_OFFICE_CODE.</summary>
        public string? HeadOfficeCode { get; set; }

        /// <summary>Gets or sets trouble_ticket.BRANCH_OFFICE_CODE.</summary>
        public string? BranchOfficeCode { get; set; }

        /// <summary>Gets or sets trouble_ticket.STATUS (1 Posted, 2 Completed, 3 In Progress, 4 Clarification).</summary>
        public int Status { get; set; }

        /// <summary>Gets or sets the status name (Posted, Completed, In Progress, Clarification).</summary>
        public string? StatusName { get; set; }

        /// <summary>Gets or sets trouble_ticket.PRIORITY (1 High, 2 Medium, 3 Low).</summary>
        public int Priority { get; set; }

        /// <summary>Gets or sets the priority name (High, Medium, Low).</summary>
        public string? PriorityName { get; set; }

        /// <summary>Gets or sets trouble_ticket.COMPLETED_DATE in the legacy format.</summary>
        public string? CompletedOn { get; set; }

        /// <summary>Gets or sets the replies of the ticket, oldest first.</summary>
        public List<TicketReplyResult> Replies { get; set; } = [];
    }
}
