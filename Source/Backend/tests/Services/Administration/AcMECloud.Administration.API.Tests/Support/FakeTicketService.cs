namespace AcMECloud.Administration.API.Tests.Support
{
    /// <summary>
    /// Hand-written ITicketService for the controller tests: returns <see cref="Result"/> and records the method and the bound DTO.
    /// </summary>
    public sealed class FakeTicketService: ITicketService
    {
        /// <summary>Gets or sets the result every method returns.</summary>
        public ResultArgs Result { get; set; } = new ResultArgs { StatusCode = ErrorCodes.Success };

        /// <summary>Gets the names of the methods called, in order.</summary>
        public List<string> Calls { get; } = [];

        /// <summary>Gets the DTO of the last call.</summary>
        public object? LastInput { get; private set; }

        /// <summary>
        /// Records the call and returns <see cref="Result"/>.
        /// </summary>
        private Task<ResultArgs> Record(string method, object? input)
        {
            Calls.Add(method);
            LastInput = input;
            return Task.FromResult(Result);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The query.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> GetTicketsAsync(TicketListQueryDTO input)
        {
            return Record(nameof(GetTicketsAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> GetTicketHeadOfficesAsync()
        {
            return Record(nameof(GetTicketHeadOfficesAsync), null);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The identifier.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> GetTicketByIdAsync(TicketIdDTO input)
        {
            return Record(nameof(GetTicketByIdAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The reply.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> SaveReplyAsync(TicketReplyDTO input)
        {
            return Record(nameof(SaveReplyAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The status.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> UpdateTicketStatusAsync(TicketStatusDTO input)
        {
            return Record(nameof(UpdateTicketStatusAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The edit.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> UpdateTicketAsync(TicketUpdateDTO input)
        {
            return Record(nameof(UpdateTicketAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The identifier.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> DeleteTicketAsync(TicketIdDTO input)
        {
            return Record(nameof(DeleteTicketAsync), input);
        }
    }
}
