namespace AcMECloud.Reports.API.Validators.Reports
{
    /// <summary>
    /// FluentValidation validator for ReportsDTO in the Reports microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class ReportsDTOValidator: AbstractValidator<ReportsDTO>
    {
    }
}
