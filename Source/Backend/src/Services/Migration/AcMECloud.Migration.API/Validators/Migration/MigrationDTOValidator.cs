namespace AcMECloud.Migration.API.Validators.Migration
{
    /// <summary>
    /// FluentValidation validator for MigrationDTO in the Migration microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class MigrationDTOValidator: AbstractValidator<MigrationDTO>
    {
    }
}
