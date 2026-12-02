namespace AcMECloud.Payroll.API.Validators.Payroll
{
    /// <summary>
    /// FluentValidation validator for PayrollDTO in the Payroll microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class PayrollDTOValidator: AbstractValidator<PayrollDTO>
    {
    }
}
