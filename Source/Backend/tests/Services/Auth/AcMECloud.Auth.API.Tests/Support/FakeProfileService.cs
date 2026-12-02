namespace AcMECloud.Auth.API.Tests.Support
{
    /// <summary>
    /// Hand-written IProfileService for the controller tests: returns <see cref="Result"/> and records the method and the bound DTO.
    /// </summary>
    public sealed class FakeProfileService: IProfileService
    {
        /// <summary>Gets or sets the result every method returns.</summary>
        public ResultArgs Result { get; set; } = new ResultArgs { StatusCode = ErrorCodes.Success };

        /// <summary>Gets the names of the methods called, in order.</summary>
        public List<string> Calls { get; } = [];

        /// <summary>Gets the DTO of the last call.</summary>
        public object? LastInput { get; private set; }

        /// <summary>Records the call.</summary>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> GetMyProfileAsync()
        {
            Calls.Add(nameof(GetMyProfileAsync));
            return Task.FromResult(Result);
        }

        /// <summary>Records the call.</summary>
        /// <param name="input">The profile.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> UpdateMyProfileAsync(ProfileDTO input)
        {
            Calls.Add(nameof(UpdateMyProfileAsync));
            LastInput = input;
            return Task.FromResult(Result);
        }
    }
}
