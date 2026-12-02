namespace AcMECloud.Administration.Application.Tests.Support
{
    /// <summary>
    /// Hand-written ITicketRepository over an in-memory list of trouble_ticket rows; records the writes.
    /// </summary>
    public sealed class FakeTicketRepository: ITicketRepository
    {
        /// <summary>Gets the rows by TICKET_ID.</summary>
        public Dictionary<int, TicketStateResult> Rows { get; } = [];

        /// <summary>Gets the rows inserted.</summary>
        public List<TicketSaveDTO> Added { get; } = [];

        /// <summary>Gets the rows updated.</summary>
        public List<TicketSaveDTO> Updated { get; } = [];

        /// <summary>Gets the status changes.</summary>
        public List<TicketStatusDTO> StatusChanges { get; } = [];

        /// <summary>Gets the identifiers deleted.</summary>
        public List<int> Deleted { get; } = [];

        /// <summary>Gets the last list query.</summary>
        public TicketListQueryDTO? LastQuery { get; private set; }

        /// <summary>Gets or sets a value indicating whether every call throws.</summary>
        public bool Throws { get; set; }

        /// <summary>
        /// Adds a ticket (REPLIED_TICKET_ID 0).
        /// </summary>
        /// <param name="ticketId">The TICKET_ID.</param>
        /// <param name="postedBy">The POSTED_BY.</param>
        /// <param name="status">The STATUS.</param>
        public void AddTicket(int ticketId, int postedBy, int status)
        {
            Rows[ticketId] = new TicketStateResult { TicketId = ticketId, Subject = $"Subject {ticketId}", Priority = 2, PostedBy = postedBy, Status = status, TicketStatus = status };
        }

        /// <summary>
        /// Adds a reply to a ticket already added.
        /// </summary>
        /// <param name="ticketId">The reply's TICKET_ID.</param>
        /// <param name="parentId">The ticket replied to.</param>
        /// <param name="postedBy">The POSTED_BY.</param>
        public void AddReply(int ticketId, int parentId, int postedBy)
        {
            Rows[ticketId] = new TicketStateResult { TicketId = ticketId, RepliedTicketId = parentId, Subject = $"Re: Subject {parentId}", Priority = 1, PostedBy = postedBy, Status = 0, TicketStatus = Rows[parentId].Status };
        }

        /// <summary>Throws when <see cref="Throws"/> is set.</summary>
        private void ThrowIfSet()
        {
            if (Throws)
            {
                throw new InvalidOperationException(nameof(FakeTicketRepository));
            }
        }

        /// <summary>Returns the tickets as one page.</summary>
        /// <param name="input">The query.</param>
        /// <returns>The page.</returns>
        public Task<PagedResult<TicketResult>> GetTicketsAsync(TicketListQueryDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            ThrowIfSet();
            LastQuery = input;
            var items = Rows.Values.Where(row => row.RepliedTicketId == 0).Select(row => new TicketResult { TicketId = row.TicketId, Subject = row.Subject, Status = row.Status }).ToList();
            return Task.FromResult(new PagedResult<TicketResult> { Items = items, TotalCount = items.Count, PageNumber = input.PageNumber, PageSize = input.PageSize });
        }

        /// <summary>Returns a ticket, or null for a reply or an unknown identifier.</summary>
        /// <param name="ticketId">The TICKET_ID.</param>
        /// <returns>The ticket.</returns>
        public Task<TicketResult?> GetTicketByIdAsync(int ticketId)
        {
            ThrowIfSet();
            var row = Rows.GetValueOrDefault(ticketId);
            return Task.FromResult(row is null || row.RepliedTicketId != 0 ? null : new TicketResult { TicketId = row.TicketId, Subject = row.Subject, Status = row.Status });
        }

        /// <summary>Returns one head office.</summary>
        /// <returns>The head offices.</returns>
        public Task<List<TicketHeadOfficeResult>> GetHeadOfficesAsync()
        {
            ThrowIfSet();
            return Task.FromResult(new List<TicketHeadOfficeResult> { new() { HeadOfficeCode = "HO1" } });
        }

        /// <summary>Returns the row's state, or null.</summary>
        /// <param name="ticketId">The TICKET_ID.</param>
        /// <returns>The state.</returns>
        public Task<TicketStateResult?> GetTicketStateAsync(int ticketId)
        {
            ThrowIfSet();
            return Task.FromResult(Rows.GetValueOrDefault(ticketId));
        }

        /// <summary>Records the insert.</summary>
        /// <param name="input">The row.</param>
        /// <returns>1.</returns>
        public Task<int> AddTicketAsync(TicketSaveDTO input)
        {
            Added.Add(input);
            return Task.FromResult(1);
        }

        /// <summary>Records the update.</summary>
        /// <param name="input">The row.</param>
        /// <returns>1.</returns>
        public Task<int> UpdateTicketAsync(TicketSaveDTO input)
        {
            Updated.Add(input);
            return Task.FromResult(1);
        }

        /// <summary>Records the status change.</summary>
        /// <param name="input">The ticket and status.</param>
        /// <returns>1.</returns>
        public Task<int> UpdateTicketStatusAsync(TicketStatusDTO input)
        {
            StatusChanges.Add(input);
            return Task.FromResult(1);
        }

        /// <summary>Records the delete.</summary>
        /// <param name="ticketId">The TICKET_ID.</param>
        /// <returns>1.</returns>
        public Task<int> DeleteTicketAsync(int ticketId)
        {
            Deleted.Add(ticketId);
            return Task.FromResult(1);
        }
    }
}
