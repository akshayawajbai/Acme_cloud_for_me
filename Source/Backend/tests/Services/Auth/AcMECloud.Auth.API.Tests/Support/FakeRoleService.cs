namespace AcMECloud.Auth.API.Tests.Support
{
    /// <summary>
    /// Hand-written IRoleService for the controller tests: returns <see cref="Result"/> and records the method and the bound DTO.
    /// </summary>
    public sealed class FakeRoleService: IRoleService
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
        public Task<ResultArgs> GetRolesAsync()
        {
            return Record(nameof(GetRolesAsync), null);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The identifier.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> GetRoleByIdAsync(RoleIdDTO input)
        {
            return Record(nameof(GetRoleByIdAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The name.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> SaveRoleAsync(RoleDTO input)
        {
            return Record(nameof(SaveRoleAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The role and name.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> UpdateRoleAsync(RoleUpdateDTO input)
        {
            return Record(nameof(UpdateRoleAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The identifier.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> DeleteRoleAsync(RoleIdDTO input)
        {
            return Record(nameof(DeleteRoleAsync), input);
        }
    }
}
