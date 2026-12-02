namespace AcMECloud.Finance.API.Tests.Controllers.Finance
{
    /// <summary>
    /// Checks that <see cref="FinanceController"/> and every other controller of the Finance API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class FinanceControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(FinanceController).Assembly);

            Assert.Empty(problems);
        }
    }
}
