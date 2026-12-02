namespace AcMECloud.Administration.API.Controllers.Ticket
{
    /// <summary>
    /// API controller of the Reply Ticket page of the admin portal in the Administration microservice (route api/v1/Ticket/{Action}, gateway /administration),
    /// phase Admin 07 (legacy TroubleTicketingView.aspx). Every action needs the bearer token; the service also checks the action's own right of
    /// the Reply Ticket page (Ticketing.ReplyTicket/View, Reply, Status, Edit, Delete; ADR-016) on the server.
    /// Service Responsibility:
    /// - ITicketService applies the legacy rules and returns ResultArgs.
    /// </summary>
    /// <param name="service">The ticket service.</param>
    [Authorize]
    [PortalAccess(PortalName.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerModuleDoc.Administration)]
    [SwaggerTag(AdministrationSwaggerOperationDocs.TicketControllerDescription)]
    public class TicketController(ITicketService service): BaseController
    {
        #region GET Methods

        /// <summary>
        /// Lists one page of tickets with their replies.
        /// </summary>
        /// <remarks>
        /// Purpose: The Reply Ticket list.
        /// Request Flow: Client API GET -> TicketController.GetTickets() -> ITicketService.GetTicketsAsync().
        /// Validation Details: TicketListQueryDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls ITicketService.GetTicketsAsync().
        /// Response Details: ResultArgs with PagedResult of TicketResult.
        /// </remarks>
        /// <param name="input">The page, search and filters (query string).</param>
        /// <returns>The page of tickets.</returns>
        /// <response code="200">The page of tickets.</response>
        /// <response code="400">The paging or a filter is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold Ticketing.ReplyTicket/View.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Administration.GetTickets)]
        [SwaggerOperation(Summary = AdministrationSwaggerOperationDocs.GetTicketsSummary, Description = AdministrationSwaggerOperationDocs.GetTicketsDescription)]
        public async Task<IActionResult> GetTickets([FromQuery] TicketListQueryDTO input)
        {
            return ApiResultArgs(await service.GetTicketsAsync(input), APIHttpType.HttpGet);
        }

        /// <summary>
        /// Lists the head offices that have posted a ticket.
        /// </summary>
        /// <remarks>
        /// Purpose: The head office filter of the list.
        /// Request Flow: Client API GET -> TicketController.GetTicketHeadOffices() -> ITicketService.GetTicketHeadOfficesAsync().
        /// Validation Details: None (no input).
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls ITicketService.GetTicketHeadOfficesAsync().
        /// Response Details: ResultArgs with the head offices.
        /// </remarks>
        /// <returns>The head offices.</returns>
        /// <response code="200">The head offices.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold Ticketing.ReplyTicket/View.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Administration.GetTicketHeadOffices)]
        [SwaggerOperation(Summary = AdministrationSwaggerOperationDocs.GetTicketHeadOfficesSummary, Description = AdministrationSwaggerOperationDocs.GetTicketHeadOfficesDescription)]
        public async Task<IActionResult> GetTicketHeadOffices()
        {
            return ApiResultArgs(await service.GetTicketHeadOfficesAsync(), APIHttpType.HttpGet);
        }

        /// <summary>
        /// Reads one ticket with its replies.
        /// </summary>
        /// <remarks>
        /// Purpose: The Ticket Details page.
        /// Request Flow: Client API GET -> TicketController.GetTicketById() -> ITicketService.GetTicketByIdAsync().
        /// Validation Details: TicketIdDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls ITicketService.GetTicketByIdAsync().
        /// Response Details: ResultArgs with the ticket.
        /// </remarks>
        /// <param name="input">The ticket identifier (query string).</param>
        /// <returns>The ticket.</returns>
        /// <response code="200">The ticket with its replies.</response>
        /// <response code="400">The identifier is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold Ticketing.ReplyTicket/View.</response>
        /// <response code="404">No such ticket.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpGet]
        [ActionName(ApiActionName.Administration.GetTicketById)]
        [SwaggerOperation(Summary = AdministrationSwaggerOperationDocs.GetTicketByIdSummary, Description = AdministrationSwaggerOperationDocs.GetTicketByIdDescription)]
        public async Task<IActionResult> GetTicketById([FromQuery] TicketIdDTO input)
        {
            return ApiResultArgs(await service.GetTicketByIdAsync(input), APIHttpType.HttpGet);
        }

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Saves a reply to a ticket.
        /// </summary>
        /// <remarks>
        /// Purpose: The reply form of the Ticket Details page.
        /// Request Flow: Client API POST -> TicketController.SaveReply() -> ITicketService.SaveReplyAsync().
        /// Validation Details: TicketReplyDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls ITicketService.SaveReplyAsync().
        /// Response Details: ResultArgs of the save.
        /// </remarks>
        /// <param name="input">The ticket and the reply text (body).</param>
        /// <returns>The outcome of the save.</returns>
        /// <response code="201">The reply was saved.</response>
        /// <response code="400">The input is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold Ticketing.ReplyTicket/Reply.</response>
        /// <response code="404">No such ticket.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPost]
        [ActionName(ApiActionName.Administration.SaveReply)]
        [SwaggerOperation(Summary = AdministrationSwaggerOperationDocs.SaveReplySummary, Description = AdministrationSwaggerOperationDocs.SaveReplyDescription)]
        public async Task<IActionResult> SaveReply([FromBody] TicketReplyDTO input)
        {
            return ApiResultArgs(await service.SaveReplyAsync(input), APIHttpType.HttpPost);
        }

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Changes the status of a ticket.
        /// </summary>
        /// <remarks>
        /// Purpose: The Complete, In Progress and Clarification buttons.
        /// Request Flow: Client API PUT -> TicketController.UpdateTicketStatus() -> ITicketService.UpdateTicketStatusAsync().
        /// Validation Details: TicketStatusDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls ITicketService.UpdateTicketStatusAsync().
        /// Response Details: ResultArgs of the change.
        /// </remarks>
        /// <param name="input">The ticket and its new status (body).</param>
        /// <returns>The outcome of the change.</returns>
        /// <response code="200">The status was changed.</response>
        /// <response code="400">The input is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold Ticketing.ReplyTicket/Status.</response>
        /// <response code="404">No such ticket.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPut]
        [ActionName(ApiActionName.Administration.UpdateTicketStatus)]
        [SwaggerOperation(Summary = AdministrationSwaggerOperationDocs.UpdateTicketStatusSummary, Description = AdministrationSwaggerOperationDocs.UpdateTicketStatusDescription)]
        public async Task<IActionResult> UpdateTicketStatus([FromBody] TicketStatusDTO input)
        {
            return ApiResultArgs(await service.UpdateTicketStatusAsync(input), APIHttpType.HttpPut);
        }

        /// <summary>
        /// Edits a ticket or reply the signed-in user posted.
        /// </summary>
        /// <remarks>
        /// Purpose: The edit form of one's own post.
        /// Request Flow: Client API PUT -> TicketController.UpdateTicket() -> ITicketService.UpdateTicketAsync().
        /// Validation Details: TicketUpdateDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls ITicketService.UpdateTicketAsync().
        /// Response Details: ResultArgs of the edit.
        /// </remarks>
        /// <param name="input">The post and its new subject and text (body).</param>
        /// <returns>The outcome of the edit.</returns>
        /// <response code="200">The post was updated.</response>
        /// <response code="400">The input is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold Ticketing.ReplyTicket/Edit, or the caller did not post it.</response>
        /// <response code="404">No such ticket or reply.</response>
        /// <response code="422">The ticket is completed.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpPut]
        [ActionName(ApiActionName.Administration.UpdateTicket)]
        [SwaggerOperation(Summary = AdministrationSwaggerOperationDocs.UpdateTicketSummary, Description = AdministrationSwaggerOperationDocs.UpdateTicketDescription)]
        public async Task<IActionResult> UpdateTicket([FromBody] TicketUpdateDTO input)
        {
            return ApiResultArgs(await service.UpdateTicketAsync(input), APIHttpType.HttpPut);
        }

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes a ticket or reply the signed-in user posted.
        /// </summary>
        /// <remarks>
        /// Purpose: The delete of one's own post.
        /// Request Flow: Client API DELETE -> TicketController.DeleteTicket() -> ITicketService.DeleteTicketAsync().
        /// Validation Details: TicketIdDTOValidator runs before the action.
        /// Business Logic: None at the controller level; delegates to the service layer.
        /// Service Interaction: Calls ITicketService.DeleteTicketAsync().
        /// Response Details: ResultArgs of the delete.
        /// </remarks>
        /// <param name="input">The post identifier (query string).</param>
        /// <returns>The outcome of the delete.</returns>
        /// <response code="200">The post was deleted.</response>
        /// <response code="400">The identifier is invalid.</response>
        /// <response code="401">No valid token, or the caller is unknown or inactive.</response>
        /// <response code="403">The caller's role does not hold Ticketing.ReplyTicket/Delete, or the caller did not post it.</response>
        /// <response code="404">No such ticket or reply.</response>
        /// <response code="422">The ticket is completed.</response>
        /// <response code="500">Internal server error occurred.</response>
        [HttpDelete]
        [ActionName(ApiActionName.Administration.DeleteTicket)]
        [SwaggerOperation(Summary = AdministrationSwaggerOperationDocs.DeleteTicketSummary, Description = AdministrationSwaggerOperationDocs.DeleteTicketDescription)]
        public async Task<IActionResult> DeleteTicket([FromQuery] TicketIdDTO input)
        {
            return ApiResultArgs(await service.DeleteTicketAsync(input), APIHttpType.HttpDelete);
        }

        #endregion DELETE Methods
    }
}
