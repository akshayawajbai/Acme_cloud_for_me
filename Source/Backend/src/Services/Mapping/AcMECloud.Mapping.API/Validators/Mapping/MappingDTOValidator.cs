namespace AcMECloud.Mapping.API.Validators.Mapping
{
    /// <summary>
    /// FluentValidation validator for MappingDTO in the Mapping microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class MappingDTOValidator: AbstractValidator<MappingDTO>
    {
    }
}
