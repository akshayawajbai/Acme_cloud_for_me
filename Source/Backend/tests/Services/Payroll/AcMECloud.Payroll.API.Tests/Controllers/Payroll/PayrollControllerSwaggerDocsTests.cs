namespace AcMECloud.Payroll.API.Tests.Controllers.Payroll
{
    /// <summary>
    /// Checks that <see cref="PayrollController"/> and every other controller of the Payroll API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class PayrollControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(PayrollController).Assembly);

            Assert.Empty(problems);
        }
    }
}
