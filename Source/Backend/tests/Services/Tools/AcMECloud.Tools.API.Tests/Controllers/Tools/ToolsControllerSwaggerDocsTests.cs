namespace AcMECloud.Tools.API.Tests.Controllers.Tools
{
    /// <summary>
    /// Checks that <see cref="ToolsController"/> and every other controller of the Tools API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class ToolsControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(ToolsController).Assembly);

            Assert.Empty(problems);
        }
    }
}
