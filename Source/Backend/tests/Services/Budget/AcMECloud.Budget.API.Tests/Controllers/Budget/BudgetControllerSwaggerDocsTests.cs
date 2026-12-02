namespace AcMECloud.Budget.API.Tests.Controllers.Budget
{
    /// <summary>
    /// Checks that <see cref="BudgetController"/> and every other controller of the Budget API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class BudgetControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(BudgetController).Assembly);

            Assert.Empty(problems);
        }
    }
}
