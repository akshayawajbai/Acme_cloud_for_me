namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// A clock the tests move by hand (no mocking or time-testing package is referenced).
    /// </summary>
    public sealed class FakeTimeProvider: TimeProvider
    {
        /// <summary>Gets or sets the current UTC time; it starts at the real time so cache expiries stay in the future.</summary>
        public DateTimeOffset Now { get; set; } = DateTimeOffset.UtcNow;

        /// <summary>
        /// Gets the current UTC time of the fake clock.
        /// </summary>
        /// <returns><see cref="Now"/>.</returns>
        public override DateTimeOffset GetUtcNow()
        {
            return Now;
        }
    }
}
