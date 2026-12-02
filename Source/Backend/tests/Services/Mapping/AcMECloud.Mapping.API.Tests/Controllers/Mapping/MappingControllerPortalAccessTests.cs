namespace AcMECloud.Mapping.API.Tests.Controllers.Mapping
{
    /// <summary>
    /// Checks that every action of the Mapping API either is reachable before sign-in ([AllowAnonymous]) or declares the portals it serves
    /// ([PortalAccess] on the action or its controller, ADR-021), so no action can serve a token of every portal.
    /// </summary>
    public sealed class MappingControllerPortalAccessTests
    {
        [Fact]
        public void Controllers_EveryActionIsAnonymousOrDeclaresItsPortals()
        {
            var problems = PortalAccessInspector.FindUndeclaredActions(typeof(MappingController).Assembly);

            Assert.Empty(problems);
        }
    }
}
