namespace AcMECloud.Administration.Infrastructure.Models.Input.Ticket
{
    /// <summary>
    /// The query of Ticket/GetTickets: the page, the search text and the filters of the legacy list (head office, branch office) plus the status
    /// (D-07.5). An empty filter does not filter.
    /// </summary>
    public class TicketListQueryDTO: PagedQueryDTO
    {
        /// <summary>
        /// Gets or sets trouble_ticket.HEAD_OFFICE_CODE to filter on, or null for every head office.
        /// </summary>
        public string? HeadOfficeCode { get; set; }

        /// <summary>
        /// Gets or sets trouble_ticket.BRANCH_OFFICE_CODE to filter on, or null for every branch office.
        /// </summary>
        public string? BranchOfficeCode { get; set; }

        /// <summary>
        /// Gets or sets trouble_ticket.STATUS to filter on (1 to 4), or null for every status.
        /// </summary>
        public int? Status { get; set; }
    }
}
