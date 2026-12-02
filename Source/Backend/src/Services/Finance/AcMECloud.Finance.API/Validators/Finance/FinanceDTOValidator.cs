namespace AcMECloud.Finance.API.Validators.Finance
{
    /// <summary>
    /// FluentValidation validator for FinanceDTO in the Finance microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class FinanceDTOValidator: AbstractValidator<FinanceDTO>
    {
    }
}
