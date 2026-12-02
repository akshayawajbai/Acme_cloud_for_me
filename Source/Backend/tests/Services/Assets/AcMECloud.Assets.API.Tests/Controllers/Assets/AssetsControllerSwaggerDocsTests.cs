namespace AcMECloud.Assets.API.Tests.Controllers.Assets
{
    /// <summary>
    /// Checks that <see cref="AssetsController"/> and every other controller of the Assets API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class AssetsControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(AssetsController).Assembly);

            Assert.Empty(problems);
        }
    }
}
