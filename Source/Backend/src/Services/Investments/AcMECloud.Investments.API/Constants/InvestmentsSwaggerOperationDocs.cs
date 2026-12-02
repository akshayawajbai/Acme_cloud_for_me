namespace AcMECloud.Investments.API.Constants
{
    /// <summary>
    /// Swagger text of the Investments microservice. The controller description is used in
    /// <c>[SwaggerTag(InvestmentsSwaggerOperationDocs.InvestmentsControllerDescription)]</c> on the controller; the operation summary and description are used in
    /// <c>[SwaggerOperation(Summary = InvestmentsSwaggerOperationDocs.GetXxxSummary, Description = InvestmentsSwaggerOperationDocs.GetXxxDescription)]</c> on every action.
    /// Operation constants come in pairs per endpoint, named after the action: <c>{Action}Summary</c> (a few words) and <c>{Action}Description</c>
    /// (one sentence). When the service grows beyond one feature, group them in nested classes per feature.
    /// </summary>
    public static class InvestmentsSwaggerOperationDocs
    {
        /// <summary>Text shown under the controller name on the Swagger and Scalar pages.</summary>
        public const string InvestmentsControllerDescription = "Endpoints for Investments operations.";
    }
}
