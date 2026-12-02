namespace AcMECloud.Payroll.API.Tests.Controllers.Payroll
{
    /// <summary>
    /// Checks that every action of the Payroll API either is reachable before sign-in ([AllowAnonymous]) or declares the portals it serves
    /// ([PortalAccess] on the action or its controller, ADR-021), so no action can serve a token of every portal.
    /// </summary>
    public sealed class PayrollControllerPortalAccessTests
    {
        [Fact]
        public void Controllers_EveryActionIsAnonymousOrDeclaresItsPortals()
        {
            var problems = PortalAccessInspector.FindUndeclaredActions(typeof(PayrollController).Assembly);

            Assert.Empty(problems);
        }
    }
}
