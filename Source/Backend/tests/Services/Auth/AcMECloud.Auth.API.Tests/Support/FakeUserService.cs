namespace AcMECloud.Auth.API.Tests.Support
{
    /// <summary>
    /// Hand-written IUserService for the controller tests: returns <see cref="Result"/> and records the method and the bound DTO.
    /// </summary>
    public sealed class FakeUserService: IUserService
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
        public Task<ResultArgs> GetUsersAsync()
        {
            return Record(nameof(GetUsersAsync), null);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The identifier.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> GetUserByIdAsync(UserIdDTO input)
        {
            return Record(nameof(GetUserByIdAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The user name.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> CheckUserNameAsync(AccountUserNameDTO input)
        {
            return Record(nameof(CheckUserNameAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> GetRoleOptionsAsync()
        {
            return Record(nameof(GetRoleOptionsAsync), null);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The form.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> SaveUserAsync(UserAddDTO input)
        {
            return Record(nameof(SaveUserAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The form.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> UpdateUserAsync(UserUpdateDTO input)
        {
            return Record(nameof(UpdateUserAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The status.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> UpdateUserStatusAsync(UserStatusDTO input)
        {
            return Record(nameof(UpdateUserStatusAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The identifier.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> ResetUserPasswordAsync(UserIdDTO input)
        {
            return Record(nameof(ResetUserPasswordAsync), input);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The identifier.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> DeleteUserAsync(UserIdDTO input)
        {
            return Record(nameof(DeleteUserAsync), input);
        }
    }
}
