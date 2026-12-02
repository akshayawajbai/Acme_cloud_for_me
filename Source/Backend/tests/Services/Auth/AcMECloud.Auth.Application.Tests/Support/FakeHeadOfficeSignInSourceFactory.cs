namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Hand-written IHeadOfficeSignInSourceFactory for the head-office sign-in tests (phase HeadOffice 01): the head offices it knows, with their
    /// state and name, all bound to one fake user source standing for their own database, and the codes it was asked for.
    /// </summary>
    public sealed class FakeHeadOfficeSignInSourceFactory: IHeadOfficeSignInSourceFactory
    {
        /// <summary>
        /// Gets the known head offices by lower-case code: their state and name. An unknown code answers NotFound.
        /// </summary>
        public Dictionary<string, (HeadOfficeSourceState State, string Name)> HeadOffices { get; } = [];

        /// <summary>
        /// Gets or sets the user source of the head offices' own database (one fake for all of them).
        /// </summary>
        public ISignInUserSource Source { get; set; } = new FakeSignInUserSource();

        /// <summary>
        /// Gets the codes the factory was asked to resolve, in order.
        /// </summary>
        public List<string> Asked { get; } = [];

        /// <summary>
        /// Resolves a head office from <see cref="HeadOffices"/>; the source is set only when the state is Ready.
        /// </summary>
        /// <param name="headOfficeCode">The head-office code.</param>
        /// <returns>The outcome.</returns>
        public Task<HeadOfficeSourceResult> ForHeadOfficeAsync(string headOfficeCode)
        {
            ArgumentNullException.ThrowIfNull(headOfficeCode);
            string code = headOfficeCode.ToLowerInvariant();
            Asked.Add(code);
            return Task.FromResult(HeadOffices.TryGetValue(code, out var headOffice)
                ? new HeadOfficeSourceResult { State = headOffice.State, HeadOfficeCode = code, HeadOfficeName = headOffice.Name, Source = headOffice.State == HeadOfficeSourceState.Ready ? Source : null }
                : new HeadOfficeSourceResult { State = HeadOfficeSourceState.NotFound, HeadOfficeCode = code });
        }
    }
}
