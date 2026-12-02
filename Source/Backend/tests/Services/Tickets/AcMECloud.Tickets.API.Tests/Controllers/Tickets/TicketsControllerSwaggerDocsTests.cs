namespace AcMECloud.Tickets.API.Tests.Controllers.Tickets
{
    /// <summary>
    /// Checks that <see cref="TicketsController"/> and every other controller of the Tickets API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class TicketsControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(TicketsController).Assembly);

            Assert.Empty(problems);
        }
    }
}
