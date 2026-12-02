namespace AcMECloud.Auth.API.Tests.Support
{
    /// <summary>
    /// Hand-written IAuthenticationService for the controller tests: returns <see cref="Result"/> and records the method and the bound DTO.
    /// </summary>
    public sealed class FakeAuthenticationService: IAuthenticationService
    {
        /// <summary>Gets or sets the result every method returns.</summary>
        public ResultArgs Result { get; set; } = new ResultArgs();

        /// <summary>Gets the names of the methods called, in order.</summary>
        public List<string> Calls { get; } = [];

        /// <summary>Gets the DTO of the last call.</summary>
        public object? LastInput { get; private set; }

        /// <summary>
        /// Records the call and returns <see cref="Result"/>.
        /// </summary>
        /// <param name="input">The sign-in body.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> SignInAsync(SignInDTO input)
        {
            Calls.Add(nameof(SignInAsync));
            LastInput = input;
            return Task.FromResult(Result);
        }

        /// <summary>
        /// Records the call and returns <see cref="Result"/>.
        /// </summary>
        /// <param name="input">The exchange body.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> ExchangeSsoCodeAsync(ExchangeSsoCodeDTO input)
        {
            Calls.Add(nameof(ExchangeSsoCodeAsync));
            LastInput = input;
            return Task.FromResult(Result);
        }

        /// <summary>
        /// Records the call and returns <see cref="Result"/>.
        /// </summary>
        /// <param name="input">The forgot password body.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> ForgotPasswordAsync(AccountUserNameDTO input)
        {
            Calls.Add(nameof(ForgotPasswordAsync));
            LastInput = input;
            return Task.FromResult(Result);
        }

        /// <summary>
        /// Records the call and returns <see cref="Result"/>.
        /// </summary>
        /// <param name="input">The send-code body.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> SendResetCodeAsync(SendResetCodeDTO input)
        {
            Calls.Add(nameof(SendResetCodeAsync));
            LastInput = input;
            return Task.FromResult(Result);
        }

        /// <summary>
        /// Records the call and returns <see cref="Result"/>.
        /// </summary>
        /// <param name="input">The verify-code body.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> VerifyResetCodeAsync(VerifyResetCodeDTO input)
        {
            Calls.Add(nameof(VerifyResetCodeAsync));
            LastInput = input;
            return Task.FromResult(Result);
        }

        /// <summary>
        /// Records the call and returns <see cref="Result"/>.
        /// </summary>
        /// <param name="input">The reset password body.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> ResetPasswordAsync(ResetPasswordDTO input)
        {
            Calls.Add(nameof(ResetPasswordAsync));
            LastInput = input;
            return Task.FromResult(Result);
        }

        /// <summary>
        /// Records the call and returns <see cref="Result"/>.
        /// </summary>
        /// <param name="input">The change password body.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> ChangePasswordAsync(ChangePasswordDTO input)
        {
            Calls.Add(nameof(ChangePasswordAsync));
            LastInput = input;
            return Task.FromResult(Result);
        }

        /// <summary>
        /// Records the call and returns <see cref="Result"/>.
        /// </summary>
        /// <param name="input">The switch role body.</param>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> SwitchRoleAsync(SwitchRoleDTO input)
        {
            Calls.Add(nameof(SwitchRoleAsync));
            LastInput = input;
            return Task.FromResult(Result);
        }

        /// <summary>
        /// Records the call and answers <see cref="Result"/>.
        /// </summary>
        /// <returns><see cref="Result"/>.</returns>
        public Task<ResultArgs> GetMyAccessAsync()
        {
            Calls.Add(nameof(GetMyAccessAsync));
            return Task.FromResult(Result);
        }
    }
}
