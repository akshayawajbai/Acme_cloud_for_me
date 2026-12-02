namespace AcMECloud.Office.API.Validators.Office
{
    /// <summary>
    /// FluentValidation validator for OfficeDTO in the Office microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class OfficeDTOValidator: AbstractValidator<OfficeDTO>
    {
    }
}
