namespace AcMECloud.Masters.API.Tests.Controllers.Masters
{
    /// <summary>
    /// Checks that <see cref="MastersController"/> and every other controller of the Masters API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class MastersControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(MastersController).Assembly);

            Assert.Empty(problems);
        }
    }
}
