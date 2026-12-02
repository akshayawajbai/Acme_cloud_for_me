namespace AcMECloud.Tools.API.Validators.Tools
{
    /// <summary>
    /// FluentValidation validator for ToolsDTO in the Tools microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class ToolsDTOValidator: AbstractValidator<ToolsDTO>
    {
    }
}
