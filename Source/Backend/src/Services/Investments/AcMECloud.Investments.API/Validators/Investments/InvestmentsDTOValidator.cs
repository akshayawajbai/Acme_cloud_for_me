namespace AcMECloud.Investments.API.Validators.Investments
{
    /// <summary>
    /// FluentValidation validator for InvestmentsDTO in the Investments microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class InvestmentsDTOValidator: AbstractValidator<InvestmentsDTO>
    {
    }
}
