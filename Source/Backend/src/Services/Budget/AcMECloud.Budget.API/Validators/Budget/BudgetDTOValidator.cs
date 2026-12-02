namespace AcMECloud.Budget.API.Validators.Budget
{
    /// <summary>
    /// FluentValidation validator for BudgetDTO in the Budget microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class BudgetDTOValidator: AbstractValidator<BudgetDTO>
    {
    }
}
