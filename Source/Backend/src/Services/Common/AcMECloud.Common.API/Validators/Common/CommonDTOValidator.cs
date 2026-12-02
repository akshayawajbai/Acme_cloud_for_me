namespace AcMECloud.Common.API.Validators.Common
{
    /// <summary>
    /// FluentValidation validator for CommonDTO in the Common microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class CommonDTOValidator: AbstractValidator<CommonDTO>
    {
    }
}
