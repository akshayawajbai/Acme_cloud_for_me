namespace AcMECloud.Administration.Application.Tests.Support
{
    /// <summary>
    /// A clock fixed at <see cref="Now"/>, in UTC (so the local time equals it).
    /// </summary>
    public sealed class FakeTimeProvider: TimeProvider
    {
        /// <summary>The fixed time.</summary>
        public static readonly DateTimeOffset Now = new(2026, 11, 27, 10, 30, 0, TimeSpan.Zero);

        /// <summary>Gets the UTC time zone, so GetLocalNow returns <see cref="Now"/>.</summary>
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        /// <summary>Returns the fixed time.</summary>
        /// <returns><see cref="Now"/>.</returns>
        public override DateTimeOffset GetUtcNow()
        {
            return Now;
        }
    }
}
