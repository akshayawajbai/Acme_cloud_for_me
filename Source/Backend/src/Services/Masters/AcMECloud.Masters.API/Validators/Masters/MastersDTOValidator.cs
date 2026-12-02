namespace AcMECloud.Masters.API.Validators.Masters
{
    /// <summary>
    /// FluentValidation validator for MastersDTO in the Masters microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class MastersDTOValidator: AbstractValidator<MastersDTO>
    {
    }
}
