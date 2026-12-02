namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Hand-written ISignInUserSource whose every call throws, for the exception path of each service method (500, logged).
    /// </summary>
    public sealed class ThrowingSignInUserSource: ISignInUserSource
    {
        /// <summary>Throws.</summary>
        /// <param name="userName">Not used.</param>
        /// <param name="encryptedPassword">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<SignInUserResult?> FindByCredentialsAsync(string userName, string encryptedPassword)
        {
            throw new InvalidOperationException("database down");
        }

        /// <summary>Throws.</summary>
        /// <param name="userId">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<SignInUserResult?> GetByIdAsync(int userId)
        {
            throw new InvalidOperationException("database down");
        }

        /// <summary>Throws.</summary>
        /// <param name="roleId">Not used.</param>
        /// <param name="allRights">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<List<SessionMenuEntryResult>> GetMenuAsync(int roleId, bool allRights)
        {
            throw new InvalidOperationException("database down");
        }

        /// <summary>Throws.</summary>
        /// <param name="roleId">Not used.</param>
        /// <param name="allRights">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<List<SessionRightResult>> GetRightsAsync(int roleId, bool allRights)
        {
            throw new InvalidOperationException("database down");
        }

        /// <summary>Throws.</summary>
        /// <param name="userName">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<ResetUserResult?> FindResetUserAsync(string userName)
        {
            throw new InvalidOperationException("database down");
        }

        /// <summary>Throws.</summary>
        /// <param name="userId">Not used.</param>
        /// <param name="encryptedPassword">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<bool> IsCurrentPasswordAsync(int userId, string encryptedPassword)
        {
            throw new InvalidOperationException("database down");
        }

        /// <summary>Throws.</summary>
        /// <param name="userId">Not used.</param>
        /// <param name="encryptedPassword">Not used.</param>
        /// <returns>Never returns.</returns>
        public Task<int> UpdatePasswordAsync(int userId, string encryptedPassword)
        {
            throw new InvalidOperationException("database down");
        }
    }
}
