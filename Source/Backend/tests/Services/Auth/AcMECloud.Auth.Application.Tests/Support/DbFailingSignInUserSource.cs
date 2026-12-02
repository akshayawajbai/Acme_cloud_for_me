namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Hand-written ISignInUserSource whose every call throws a MySqlException (a DbException), standing for a head-office database that does
    /// not answer: the head-office paths must answer 503 SignInNotAvailable and never fall back to another database (ADR-020).
    /// </summary>
    public sealed class DbFailingSignInUserSource: ISignInUserSource
    {
        /// <summary>Throws a connection failure.</summary>
        /// <param name="userName">Not used.</param>
        /// <param name="encryptedPassword">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<SignInUserResult?> FindByCredentialsAsync(string userName, string encryptedPassword)
        {
            throw MySqlExceptions.Create(MySqlErrorCode.UnableToConnectToHost);
        }

        /// <summary>Throws a connection failure.</summary>
        /// <param name="userId">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<SignInUserResult?> GetByIdAsync(int userId)
        {
            throw MySqlExceptions.Create(MySqlErrorCode.UnableToConnectToHost);
        }

        /// <summary>Throws a connection failure.</summary>
        /// <param name="roleId">Not used.</param>
        /// <param name="allRights">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<List<SessionMenuEntryResult>> GetMenuAsync(int roleId, bool allRights)
        {
            throw MySqlExceptions.Create(MySqlErrorCode.UnableToConnectToHost);
        }

        /// <summary>Throws a connection failure.</summary>
        /// <param name="roleId">Not used.</param>
        /// <param name="allRights">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<List<SessionRightResult>> GetRightsAsync(int roleId, bool allRights)
        {
            throw MySqlExceptions.Create(MySqlErrorCode.UnableToConnectToHost);
        }

        /// <summary>Throws a connection failure.</summary>
        /// <param name="userName">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<ResetUserResult?> FindResetUserAsync(string userName)
        {
            throw MySqlExceptions.Create(MySqlErrorCode.UnableToConnectToHost);
        }

        /// <summary>Throws a connection failure.</summary>
        /// <param name="userId">Not used.</param>
        /// <param name="encryptedPassword">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<bool> IsCurrentPasswordAsync(int userId, string encryptedPassword)
        {
            throw MySqlExceptions.Create(MySqlErrorCode.UnableToConnectToHost);
        }

        /// <summary>Throws a connection failure.</summary>
        /// <param name="userId">Not used.</param>
        /// <param name="encryptedPassword">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<int> UpdatePasswordAsync(int userId, string encryptedPassword)
        {
            throw MySqlExceptions.Create(MySqlErrorCode.UnableToConnectToHost);
        }
    }
}
