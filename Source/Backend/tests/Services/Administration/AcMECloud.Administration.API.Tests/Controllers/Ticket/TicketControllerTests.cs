namespace AcMECloud.Administration.API.Tests.Controllers.Ticket
{
    /// <summary>
    /// Tests for <see cref="TicketController"/>: the class needs a token and no action is anonymous; each action has its verb and action name,
    /// calls its service method once with the bound DTO and turns the ResultArgs status into the HTTP answer.
    /// </summary>
    public sealed class TicketControllerTests
    {
        private readonly FakeTicketService _service = new();

        /// <summary>
        /// Gets the method of an action by name.
        /// </summary>
        private static MethodInfo Action(string name)
        {
            return typeof(TicketController).GetMethod(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly) ?? throw new InvalidOperationException(name);
        }

        [Fact]
        public void Class_RequiresAToken()
        {
            Assert.NotNull(typeof(TicketController).GetCustomAttribute<AuthorizeAttribute>());
            Assert.All(typeof(TicketController).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly), method => Assert.Null(method.GetCustomAttribute<AllowAnonymousAttribute>()));
        }

        [Theory]
        [InlineData(nameof(TicketController.GetTickets), ApiActionName.Administration.GetTickets, typeof(HttpGetAttribute))]
        [InlineData(nameof(TicketController.GetTicketHeadOffices), ApiActionName.Administration.GetTicketHeadOffices, typeof(HttpGetAttribute))]
        [InlineData(nameof(TicketController.GetTicketById), ApiActionName.Administration.GetTicketById, typeof(HttpGetAttribute))]
        [InlineData(nameof(TicketController.SaveReply), ApiActionName.Administration.SaveReply, typeof(HttpPostAttribute))]
        [InlineData(nameof(TicketController.UpdateTicketStatus), ApiActionName.Administration.UpdateTicketStatus, typeof(HttpPutAttribute))]
        [InlineData(nameof(TicketController.UpdateTicket), ApiActionName.Administration.UpdateTicket, typeof(HttpPutAttribute))]
        [InlineData(nameof(TicketController.DeleteTicket), ApiActionName.Administration.DeleteTicket, typeof(HttpDeleteAttribute))]
        public void Actions_HaveTheirVerbAndName(string method, string actionName, Type verb)
        {
            var action = Action(method);
            Assert.NotNull(action.GetCustomAttribute(verb));
            Assert.Equal(actionName, action.GetCustomAttribute<ActionNameAttribute>()?.Name);
        }

        [Fact]
        public async Task GetTickets_Success_Answers200AndPassesTheQuery()
        {
            var input = new TicketListQueryDTO { HeadOfficeCode = "HO1" };
            Assert.IsType<OkObjectResult>(await new TicketController(_service).GetTickets(input));
            Assert.Equal([nameof(ITicketService.GetTicketsAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task GetTickets_Forbidden_Answers403WithTheEnvelope()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Forbidden, StatusMessage = ErrorMessages.Forbidden };
            var objectResult = Assert.IsType<ObjectResult>(await new TicketController(_service).GetTickets(new TicketListQueryDTO()));
            Assert.Equal(403, objectResult.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, Assert.IsType<ResultArgs>(objectResult.Value).StatusMessage);
        }

        [Fact]
        public async Task GetTicketHeadOffices_Unauthorized_Answers401()
        {
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnAuthorized, StatusMessage = ErrorMessages.UnAuthorized };
            Assert.IsType<UnauthorizedObjectResult>(await new TicketController(_service).GetTicketHeadOffices());
            Assert.Equal([nameof(ITicketService.GetTicketHeadOfficesAsync)], _service.Calls);
        }

        [Fact]
        public async Task GetTicketById_NotFound_Answers404AndPassesTheQuery()
        {
            var input = new TicketIdDTO { TicketId = 9 };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.NotFound, StatusMessage = AdministrationMessages.TicketNotFound };
            Assert.IsType<NotFoundObjectResult>(await new TicketController(_service).GetTicketById(input));
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task SaveReply_Created_Answers201AndPassesTheBody()
        {
            var input = new TicketReplyDTO { TicketId = 5, Description = "Text" };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.Created, StatusMessage = ErrorMessages.SavedSuccessfully };
            Assert.IsType<CreatedResult>(await new TicketController(_service).SaveReply(input));
            Assert.Equal([nameof(ITicketService.SaveReplyAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task UpdateTicketStatus_Success_Answers200AndPassesTheBody()
        {
            var input = new TicketStatusDTO { TicketId = 5, Status = 2 };
            Assert.IsType<OkObjectResult>(await new TicketController(_service).UpdateTicketStatus(input));
            Assert.Equal([nameof(ITicketService.UpdateTicketStatusAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task UpdateTicket_Completed_Answers422AndPassesTheBody()
        {
            var input = new TicketUpdateDTO { TicketId = 5, Subject = "S", Description = "D" };
            _service.Result = new ResultArgs { StatusCode = ErrorCodes.UnprocessableEntity, StatusMessage = AdministrationMessages.TicketCompleted };
            Assert.IsType<UnprocessableEntityObjectResult>(await new TicketController(_service).UpdateTicket(input));
            Assert.Equal([nameof(ITicketService.UpdateTicketAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }

        [Fact]
        public async Task DeleteTicket_Success_Answers200AndPassesTheQuery()
        {
            var input = new TicketIdDTO { TicketId = 5 };
            Assert.IsType<OkObjectResult>(await new TicketController(_service).DeleteTicket(input));
            Assert.Equal([nameof(ITicketService.DeleteTicketAsync)], _service.Calls);
            Assert.Same(input, _service.LastInput);
        }
    }
}
