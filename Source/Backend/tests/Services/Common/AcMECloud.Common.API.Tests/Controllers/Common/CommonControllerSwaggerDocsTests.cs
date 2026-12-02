namespace AcMECloud.Common.API.Tests.Controllers.Common
{
    /// <summary>
    /// Checks that <see cref="CommonController"/> and every other controller of the Common API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class CommonControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(CommonController).Assembly);

            Assert.Empty(problems);
        }
    }
}
