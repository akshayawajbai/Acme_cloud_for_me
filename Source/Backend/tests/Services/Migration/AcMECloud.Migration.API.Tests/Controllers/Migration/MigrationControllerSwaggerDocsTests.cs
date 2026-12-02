namespace AcMECloud.Migration.API.Tests.Controllers.Migration
{
    /// <summary>
    /// Checks that <see cref="MigrationController"/> and every other controller of the Migration API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class MigrationControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(MigrationController).Assembly);

            Assert.Empty(problems);
        }
    }
}
