namespace AcMECloud.Administration.Infrastructure.Interfaces.Ticket
{
    /// <summary>
    /// The tickets and replies of the existing trouble_ticket table of admin_portal (phase Admin 07, legacy TroubleTicketSQL.cs), through Dapper.
    /// </summary>
    public interface ITicketRepository
    {
        /// <summary>
        /// Reads one page of the tickets (not the replies), newest first, with the filters and search, and the replies of the page in one query.
        /// </summary>
        /// <param name="input">The page, search and filters.</param>
        /// <returns>The page of tickets with their replies and the total count.</returns>
        Task<PagedResult<TicketResult>> GetTicketsAsync(TicketListQueryDTO input);

        /// <summary>
        /// Reads one ticket (not a reply) with its replies.
        /// </summary>
        /// <param name="ticketId">trouble_ticket.TICKET_ID.</param>
        /// <returns>The ticket, or null when no ticket has the identifier.</returns>
        Task<TicketResult?> GetTicketByIdAsync(int ticketId);

        /// <summary>
        /// Reads the head offices that have posted a ticket.
        /// </summary>
        /// <returns>The head office codes, in order.</returns>
        Task<List<TicketHeadOfficeResult>> GetHeadOfficesAsync();

        /// <summary>
        /// Reads the state of one ticket or reply (parent, subject, priority, poster, status and the status of its ticket).
        /// </summary>
        /// <param name="ticketId">trouble_ticket.TICKET_ID.</param>
        /// <returns>The state, or null when no row has the identifier.</returns>
        Task<TicketStateResult?> GetTicketStateAsync(int ticketId);

        /// <summary>
        /// Inserts one row (a reply) with the existing insert.
        /// </summary>
        /// <param name="input">The column values.</param>
        /// <returns>The number of rows inserted.</returns>
        Task<int> AddTicketAsync(TicketSaveDTO input);

        /// <summary>
        /// Updates one row with the existing update (every column but STATUS).
        /// </summary>
        /// <param name="input">The column values and TICKET_ID.</param>
        /// <returns>The number of rows matched.</returns>
        Task<int> UpdateTicketAsync(TicketSaveDTO input);

        /// <summary>
        /// Sets the status of one ticket with the existing status update.
        /// </summary>
        /// <param name="input">The ticket and its new status.</param>
        /// <returns>The number of rows matched.</returns>
        Task<int> UpdateTicketStatusAsync(TicketStatusDTO input);

        /// <summary>
        /// Deletes one row with the existing delete.
        /// </summary>
        /// <param name="ticketId">trouble_ticket.TICKET_ID.</param>
        /// <returns>The number of rows deleted.</returns>
        Task<int> DeleteTicketAsync(int ticketId);
    }
}
