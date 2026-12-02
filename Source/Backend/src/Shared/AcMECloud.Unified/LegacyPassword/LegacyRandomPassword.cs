namespace AcMECloud.Unified.LegacyPassword
{
    /// <summary>
    /// The existing system's random password (Bosco.Utility CommonMethod.GetRandomPassword), used when an administrator resets a user's password:
    /// 10 different characters taken from the legacy alphabet. As the legacy, the first character of the alphabet ("a") is never taken (the legacy
    /// draws from index 1) and the alphabet holds "9" twice and no "7". The only change is the random source: a cryptographic generator instead of
    /// System.Random.
    /// </summary>
    public static class LegacyRandomPassword
    {
        /// <summary>The legacy alphabet, copied unchanged.</summary>
        public const string Alphabet = "abcdefghijklmnopqrstuvwxyz0123456989@*#$";

        /// <summary>The legacy password length.</summary>
        public const int Length = 10;

        /// <summary>
        /// Generates a password the way the existing system does.
        /// </summary>
        /// <remarks>
        /// Business Logic: draws a character at a random index from 1 to the end of <see cref="Alphabet"/> and keeps it only when the password does
        /// not hold it yet, until <see cref="Length"/> characters are kept.
        /// </remarks>
        /// <returns>The new password, 10 characters long.</returns>
        public static string Generate()
        {
            var password = new StringBuilder();
            while (password.Length < Length)
            {
                char candidate = Alphabet[RandomNumberGenerator.GetInt32(1, Alphabet.Length)];
                if (!password.ToString().Contains(candidate, StringComparison.Ordinal))
                {
                    password.Append(candidate);
                }
            }

            return password.ToString();
        }
    }
}
