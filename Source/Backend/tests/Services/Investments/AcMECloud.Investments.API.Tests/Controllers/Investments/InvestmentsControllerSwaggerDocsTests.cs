namespace AcMECloud.Investments.API.Tests.Controllers.Investments
{
    /// <summary>
    /// Checks that <see cref="InvestmentsController"/> and every other controller of the Investments API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class InvestmentsControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(InvestmentsController).Assembly);

            Assert.Empty(problems);
        }
    }
}
