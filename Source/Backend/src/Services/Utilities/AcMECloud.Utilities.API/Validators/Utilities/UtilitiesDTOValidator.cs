namespace AcMECloud.Utilities.API.Validators.Utilities
{
    /// <summary>
    /// FluentValidation validator for UtilitiesDTO in the Utilities microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class UtilitiesDTOValidator: AbstractValidator<UtilitiesDTO>
    {
    }
}
