namespace AcMECloud.Mapping.API.Tests.Controllers.Mapping
{
    /// <summary>
    /// Checks that <see cref="MappingController"/> and every other controller of the Mapping API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class MappingControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(MappingController).Assembly);

            Assert.Empty(problems);
        }
    }
}
