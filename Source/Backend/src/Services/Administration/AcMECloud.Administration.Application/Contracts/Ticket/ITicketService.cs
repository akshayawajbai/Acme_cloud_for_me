namespace AcMECloud.Administration.Application.Contracts.Ticket
{
    /// <summary>
    /// The Reply Ticket page of the admin portal (phase Admin 07, legacy TroubleTicketingView.aspx): the ticket list and details, the reply, the
    /// status change and the edit and delete of one's own posts.
    /// </summary>
    public interface ITicketService
    {
        /// <summary>Lists one page of tickets with their replies.</summary>
        /// <param name="input">The page, search and filters.</param>
        /// <returns>The ResultArgs with PagedResult of TicketResult.</returns>
        Task<ResultArgs> GetTicketsAsync(TicketListQueryDTO input);

        /// <summary>Lists the head offices that have posted a ticket.</summary>
        /// <returns>The ResultArgs with the list of TicketHeadOfficeResult.</returns>
        Task<ResultArgs> GetTicketHeadOfficesAsync();

        /// <summary>Reads one ticket with its replies.</summary>
        /// <param name="input">The ticket identifier.</param>
        /// <returns>The ResultArgs with TicketResult.</returns>
        Task<ResultArgs> GetTicketByIdAsync(TicketIdDTO input);

        /// <summary>Saves a reply to a ticket.</summary>
        /// <param name="input">The ticket and the reply text.</param>
        /// <returns>The ResultArgs of the save.</returns>
        Task<ResultArgs> SaveReplyAsync(TicketReplyDTO input);

        /// <summary>Changes the status of a ticket.</summary>
        /// <param name="input">The ticket and its new status.</param>
        /// <returns>The ResultArgs of the change.</returns>
        Task<ResultArgs> UpdateTicketStatusAsync(TicketStatusDTO input);

        /// <summary>Edits a ticket or reply the signed-in user posted.</summary>
        /// <param name="input">The post and its new subject and text.</param>
        /// <returns>The ResultArgs of the edit.</returns>
        Task<ResultArgs> UpdateTicketAsync(TicketUpdateDTO input);

        /// <summary>Deletes a ticket or reply the signed-in user posted.</summary>
        /// <param name="input">The post identifier.</param>
        /// <returns>The ResultArgs of the delete.</returns>
        Task<ResultArgs> DeleteTicketAsync(TicketIdDTO input);
    }
}
