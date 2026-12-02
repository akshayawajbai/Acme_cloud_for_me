namespace AcMECloud.Assets.API.Validators.Assets
{
    /// <summary>
    /// FluentValidation validator for AssetsDTO in the Assets microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class AssetsDTOValidator: AbstractValidator<AssetsDTO>
    {
    }
}
