namespace AcMECloud.Administration.Infrastructure.Repositories.Ticket
{
    /// <summary>
    /// Dapper (MySQL, admin_portal, D-07.2) implementation of ITicketRepository: the existing trouble_ticket table through the legacy queries of
    /// TroubleTicketSQL.cs (QueryText.cs) and the parameter names of Params.Ticket. Phase Admin 07.
    /// </summary>
    /// <param name="dapperHandler">Dapper on ConnectionStrings:ConnString (admin_portal).</param>
    public class TicketRepository(IDapperHandler dapperHandler): ITicketRepository
    {
        #region GET Methods

        /// <summary>
        /// Reads one page of the tickets, newest first, with the filters and search, and the replies of the page in one query.
        /// </summary>
        /// <remarks>
        /// Purpose: The Reply Ticket list, paged on the server (D-07.5).
        /// Repository Interaction: QueryText.TicketCountAndPage (TicketCount then TicketFetchPage, one round trip) with HEAD_OFFICE_CODE, BRANCH_OFFICE_CODE, STATUS and SEARCH as sent (NULL
        /// does not filter), OFFSET and PAGE_SIZE; then TicketFetchRepliesOfTickets with the page's TICKET_IDS in one query (skipped
        /// when the page is empty).
        /// Response Details: The page; TotalCount is the number of matching tickets.
        /// </remarks>
        /// <param name="input">The page, search and filters.</param>
        /// <returns>The page of tickets with their replies.</returns>
        public async Task<PagedResult<TicketResult>> GetTicketsAsync(TicketListQueryDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var parameters = new DynamicParameters();
            parameters.Add(Params.Ticket.HeadOfficeCode, input.HeadOfficeCode, DbType.String, size: TicketColumnLengths.HeadOfficeCode);
            parameters.Add(Params.Ticket.BranchOfficeCode, input.BranchOfficeCode, DbType.String, size: TicketColumnLengths.BranchOfficeCode);
            parameters.Add(Params.Ticket.Status, input.Status, DbType.Int32);
            parameters.Add(Params.Ticket.Search, input.Search, DbType.String, size: Paging.MaxSearchLength);
            parameters.Add(Params.Ticket.Offset, ((long)input.PageNumber - 1) * input.PageSize, DbType.Int64);
            parameters.Add(Params.Ticket.PageSize, input.PageSize, DbType.Int32);
            var (total, items) = await dapperHandler.QueryMultipleAsync(QueryText.TicketCountAndPage, parameters, async grid => (await grid.ReadSingleAsync<long>(), (await grid.ReadAsync<TicketResult>()).ToList()));
            if (items.Count > 0)
            {
                var replyParameters = new DynamicParameters();
                replyParameters.Add(Params.Ticket.TicketIds, items.Select(ticket => ticket.TicketId).ToList());
                var replies = (await dapperHandler.QueryAsync<TicketReplyResult>(QueryText.TicketFetchRepliesOfTickets, replyParameters)).ToLookup(reply => reply.RepliedTicketId);
                items.ForEach(ticket => ticket.Replies = [.. replies[ticket.TicketId]]);
            }

            return new PagedResult<TicketResult> { Items = items, TotalCount = (int)total, PageNumber = input.PageNumber, PageSize = input.PageSize };
        }

        /// <summary>
        /// Reads one ticket (not a reply) with its replies.
        /// </summary>
        /// <remarks>
        /// Purpose: The Ticket Details page.
        /// Repository Interaction: QueryText.TicketFetchById with TICKET_ID, then TicketFetchRepliesOfTickets.
        /// Response Details: The ticket, or null (also for the identifier of a reply).
        /// </remarks>
        /// <param name="ticketId">trouble_ticket.TICKET_ID.</param>
        /// <returns>The ticket, or null.</returns>
        public async Task<TicketResult?> GetTicketByIdAsync(int ticketId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Ticket.TicketId, ticketId, DbType.Int32);
            var ticket = await dapperHandler.QueryFirstOrDefaultAsync<TicketResult>(QueryText.TicketFetchById, parameters);
            if (ticket is not null)
            {
                var replyParameters = new DynamicParameters();
                replyParameters.Add(Params.Ticket.TicketIds, new List<int> { ticket.TicketId });
                ticket.Replies = [.. await dapperHandler.QueryAsync<TicketReplyResult>(QueryText.TicketFetchRepliesOfTickets, replyParameters)];
            }

            return ticket;
        }

        /// <summary>
        /// Reads the head offices that have posted a ticket.
        /// </summary>
        /// <remarks>
        /// Purpose: The head office filter of the list.
        /// Repository Interaction: QueryText.TicketHeadOfficeFetch.
        /// Response Details: The codes, in order (may be empty).
        /// </remarks>
        /// <returns>The head office codes.</returns>
        public async Task<List<TicketHeadOfficeResult>> GetHeadOfficesAsync()
        {
            return [.. await dapperHandler.QueryAsync<TicketHeadOfficeResult>(QueryText.TicketHeadOfficeFetch)];
        }

        /// <summary>
        /// Reads the state of one ticket or reply.
        /// </summary>
        /// <remarks>
        /// Purpose: The rules of a reply, a status change, an edit and a delete.
        /// Repository Interaction: QueryText.TicketFetchState with TICKET_ID.
        /// Response Details: The state, or null.
        /// </remarks>
        /// <param name="ticketId">trouble_ticket.TICKET_ID.</param>
        /// <returns>The state, or null.</returns>
        public async Task<TicketStateResult?> GetTicketStateAsync(int ticketId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Ticket.TicketId, ticketId, DbType.Int32);
            return await dapperHandler.QueryFirstOrDefaultAsync<TicketStateResult>(QueryText.TicketFetchState, parameters);
        }

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Inserts one row with the existing insert.
        /// </summary>
        /// <remarks>
        /// Purpose: A reply (legacy btnSave_Click with RepliedTicketId set).
        /// Repository Interaction: QueryText.TicketAdd (legacy TroubleTicket.Add); POSTED_DATE and COMPLETED_DATE both take the time of the save and
        /// the attachment columns are empty (D-07.4), as in the legacy page.
        /// Response Details: The number of rows inserted.
        /// </remarks>
        /// <param name="input">The column values.</param>
        /// <returns>The number of rows inserted.</returns>
        public async Task<int> AddTicketAsync(TicketSaveDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var parameters = new DynamicParameters();
            parameters.Add(Params.Ticket.HeadOfficeCode, input.HeadOfficeCode, DbType.String, size: TicketColumnLengths.HeadOfficeCode);
            parameters.Add(Params.Ticket.BranchOfficeCode, input.BranchOfficeCode, DbType.String, size: TicketColumnLengths.BranchOfficeCode);
            parameters.Add(Params.Ticket.Subject, input.Subject, DbType.String, size: TicketColumnLengths.Subject);
            parameters.Add(Params.Ticket.Description, input.Description, DbType.String, size: TicketColumnLengths.Description);
            parameters.Add(Params.Ticket.Priority, input.Priority, DbType.Int32);
            parameters.Add(Params.Ticket.PostedDate, input.PostedDate, DbType.DateTime);
            parameters.Add(Params.Ticket.CompletedDate, input.PostedDate, DbType.DateTime);
            parameters.Add(Params.Ticket.AttachFileName, TicketCodes.NoAttachment, DbType.String, size: TicketColumnLengths.AttachFileName);
            parameters.Add(Params.Ticket.PostedBy, input.PostedBy, DbType.Int32);
            parameters.Add(Params.Ticket.RepliedTicketId, input.RepliedTicketId, DbType.Int32);
            parameters.Add(Params.Ticket.UserName, input.UserName, DbType.String, size: TicketColumnLengths.UserName);
            parameters.Add(Params.Ticket.PhysicalFileName, TicketCodes.NoAttachment, DbType.String, size: TicketColumnLengths.PhysicalFileName);
            parameters.Add(Params.Ticket.Status, input.Status, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.TicketAdd, parameters);
        }

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Updates one row with the existing update.
        /// </summary>
        /// <remarks>
        /// Purpose: The edit of one's own ticket or reply (D-07.3).
        /// Repository Interaction: QueryText.TicketUpdate (legacy TroubleTicket.Update) with every column but STATUS, and TICKET_ID.
        /// Response Details: The number of rows matched.
        /// </remarks>
        /// <param name="input">The column values and TICKET_ID.</param>
        /// <returns>The number of rows matched.</returns>
        public async Task<int> UpdateTicketAsync(TicketSaveDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var parameters = new DynamicParameters();
            parameters.Add(Params.Ticket.TicketId, input.TicketId, DbType.Int32);
            parameters.Add(Params.Ticket.HeadOfficeCode, input.HeadOfficeCode, DbType.String, size: TicketColumnLengths.HeadOfficeCode);
            parameters.Add(Params.Ticket.BranchOfficeCode, input.BranchOfficeCode, DbType.String, size: TicketColumnLengths.BranchOfficeCode);
            parameters.Add(Params.Ticket.Subject, input.Subject, DbType.String, size: TicketColumnLengths.Subject);
            parameters.Add(Params.Ticket.Description, input.Description, DbType.String, size: TicketColumnLengths.Description);
            parameters.Add(Params.Ticket.Priority, input.Priority, DbType.Int32);
            parameters.Add(Params.Ticket.PostedDate, input.PostedDate, DbType.DateTime);
            parameters.Add(Params.Ticket.CompletedDate, input.PostedDate, DbType.DateTime);
            parameters.Add(Params.Ticket.AttachFileName, TicketCodes.NoAttachment, DbType.String, size: TicketColumnLengths.AttachFileName);
            parameters.Add(Params.Ticket.PostedBy, input.PostedBy, DbType.Int32);
            parameters.Add(Params.Ticket.RepliedTicketId, input.RepliedTicketId, DbType.Int32);
            parameters.Add(Params.Ticket.UserName, input.UserName, DbType.String, size: TicketColumnLengths.UserName);
            parameters.Add(Params.Ticket.PhysicalFileName, TicketCodes.NoAttachment, DbType.String, size: TicketColumnLengths.PhysicalFileName);
            return await dapperHandler.ExecuteAsync(QueryText.TicketUpdate, parameters);
        }

        /// <summary>
        /// Sets the status of one ticket.
        /// </summary>
        /// <remarks>
        /// Purpose: The Complete, In Progress and Clarification buttons.
        /// Repository Interaction: QueryText.TicketUpdateStatus (legacy TroubleTicket.UpdateStatus) with STATUS and TICKET_ID.
        /// Response Details: The number of rows matched.
        /// </remarks>
        /// <param name="input">The ticket and its new status.</param>
        /// <returns>The number of rows matched.</returns>
        public async Task<int> UpdateTicketStatusAsync(TicketStatusDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var parameters = new DynamicParameters();
            parameters.Add(Params.Ticket.Status, input.Status, DbType.Int32);
            parameters.Add(Params.Ticket.TicketId, input.TicketId, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.TicketUpdateStatus, parameters);
        }

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes one row.
        /// </summary>
        /// <remarks>
        /// Purpose: The delete of one's own ticket or reply (D-07.3).
        /// Repository Interaction: QueryText.TicketDelete (legacy TroubleTicket.Delete) with TICKET_ID.
        /// Response Details: The number of rows deleted.
        /// </remarks>
        /// <param name="ticketId">trouble_ticket.TICKET_ID.</param>
        /// <returns>The number of rows deleted.</returns>
        public async Task<int> DeleteTicketAsync(int ticketId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Ticket.TicketId, ticketId, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.TicketDelete, parameters);
        }

        #endregion DELETE Methods
    }
}
