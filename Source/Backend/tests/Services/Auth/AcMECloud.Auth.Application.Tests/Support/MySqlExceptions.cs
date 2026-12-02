namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Builds a MySqlException with a given server error code, as MySqlConnector throws for a refused statement (its constructors are not
    /// public, so the test reaches one by reflection).
    /// </summary>
    public static class MySqlExceptions
    {
        /// <summary>
        /// Creates the exception.
        /// </summary>
        /// <param name="errorCode">The MySQL error, for example DuplicateKeyEntry (1062) or RowIsReferenced2 (1451).</param>
        /// <returns>The exception.</returns>
        public static MySqlException Create(MySqlErrorCode errorCode)
        {
            var constructor = typeof(MySqlException).GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public).First(candidate => candidate.GetParameters().Length > 0 && candidate.GetParameters()[0].ParameterType == typeof(MySqlErrorCode));
            object?[] arguments = [.. constructor.GetParameters().Select(parameter => parameter.ParameterType == typeof(MySqlErrorCode) ? (object?)errorCode : parameter.ParameterType == typeof(string) ? "refused" : null)];
            return (MySqlException)constructor.Invoke(arguments);
        }
    }
}
