namespace AcMECloud.Reports.API.Constants
{
    /// <summary>
    /// Swagger text of the Reports microservice. The controller description is used in
    /// <c>[SwaggerTag(ReportsSwaggerOperationDocs.ReportsControllerDescription)]</c> on the controller; the operation summary and description are used in
    /// <c>[SwaggerOperation(Summary = ReportsSwaggerOperationDocs.GetXxxSummary, Description = ReportsSwaggerOperationDocs.GetXxxDescription)]</c> on every action.
    /// Operation constants come in pairs per endpoint, named after the action: <c>{Action}Summary</c> (a few words) and <c>{Action}Description</c>
    /// (one sentence). When the service grows beyond one feature, group them in nested classes per feature.
    /// </summary>
    public static class ReportsSwaggerOperationDocs
    {
        /// <summary>Text shown under the controller name on the Swagger and Scalar pages.</summary>
        public const string ReportsControllerDescription = "Endpoints for Reports operations.";
    }
}
