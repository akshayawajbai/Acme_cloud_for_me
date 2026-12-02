namespace AcMECloud.Administration.Infrastructure.Models.Output.Ticket
{
    /// <summary>
    /// One option of the head office filter of the ticket list (QueryText.TicketHeadOfficeFetch).
    /// </summary>
    public class TicketHeadOfficeResult
    {
        /// <summary>Gets or sets trouble_ticket.HEAD_OFFICE_CODE.</summary>
        public string? HeadOfficeCode { get; set; }
    }
}
