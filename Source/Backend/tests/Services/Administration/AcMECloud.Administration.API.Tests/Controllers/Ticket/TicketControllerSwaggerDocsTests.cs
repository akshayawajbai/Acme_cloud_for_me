namespace AcMECloud.Administration.API.Tests.Controllers.Ticket
{
    /// <summary>
    /// Checks that <see cref="TicketController"/> and every other controller of the Administration API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class TicketControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(TicketController).Assembly);

            Assert.Empty(problems);
        }
    }
}
