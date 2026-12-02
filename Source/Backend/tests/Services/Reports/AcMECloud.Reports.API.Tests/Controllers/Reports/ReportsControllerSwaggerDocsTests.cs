namespace AcMECloud.Reports.API.Tests.Controllers.Reports
{
    /// <summary>
    /// Checks that <see cref="ReportsController"/> and every other controller of the Reports API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class ReportsControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(ReportsController).Assembly);

            Assert.Empty(problems);
        }
    }
}
