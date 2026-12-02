namespace AcMECloud.Utilities.API.Tests.Controllers.Utilities
{
    /// <summary>
    /// Checks that <see cref="UtilitiesController"/> and every other controller of the Utilities API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class UtilitiesControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(UtilitiesController).Assembly);

            Assert.Empty(problems);
        }
    }
}
