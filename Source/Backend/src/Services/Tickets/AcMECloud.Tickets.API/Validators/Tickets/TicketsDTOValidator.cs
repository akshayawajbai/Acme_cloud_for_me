namespace AcMECloud.Tickets.API.Validators.Tickets
{
    /// <summary>
    /// FluentValidation validator for TicketsDTO in the Tickets microservice.
    /// Rules are added per property; it runs before the controller action.
    /// </summary>
    public class TicketsDTOValidator: AbstractValidator<TicketsDTO>
    {
    }
}
