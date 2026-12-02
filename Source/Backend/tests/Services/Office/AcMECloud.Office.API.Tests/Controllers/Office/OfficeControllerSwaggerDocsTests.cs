namespace AcMECloud.Office.API.Tests.Controllers.Office
{
    /// <summary>
    /// Checks that <see cref="OfficeController"/> and every other controller of the Office API carry the Swagger text:
    /// a group name, a tag description, and a summary and description on each action.
    /// </summary>
    public sealed class OfficeControllerSwaggerDocsTests
    {
        [Fact]
        public void Controllers_EveryControllerAndActionHasSwaggerText()
        {
            var problems = SwaggerDocsInspector.FindMissingDocs(typeof(OfficeController).Assembly);

            Assert.Empty(problems);
        }
    }
}
