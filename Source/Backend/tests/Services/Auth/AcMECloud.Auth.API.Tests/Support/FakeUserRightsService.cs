namespace AcMECloud.Auth.API.Tests.Support
{
    /// <summary>
    /// Hand-written IUserRightsService for the controller tests: returns <see cref="Result"/> and records the method and the bound DTO.
    /// </summary>
    public sealed class FakeUserRightsService: IUserRightsService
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
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> GetRightsRolesAsync()
        {
            return Record(nameof(GetRightsRolesAsync), null);
        }

        /// <summary>Records the call.</summary>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> GetMenuRightsAsync()
        {
            return Record(nameof(GetMenuRightsAsync), null);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The role.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> GetRightsByRoleAsync(RoleIdDTO input)
        {
            return Record(nameof(GetRightsByRoleAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The role and its menu rights.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> SaveRightsByRoleAsync(RoleRightsDTO input)
        {
            return Record(nameof(SaveRightsByRoleAsync), input);
        }
    }
}
