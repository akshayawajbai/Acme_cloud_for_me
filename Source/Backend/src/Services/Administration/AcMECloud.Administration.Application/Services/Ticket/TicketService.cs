namespace AcMECloud.Administration.Application.Services.Ticket
{
    /// <summary>
    /// The Reply Ticket page of the admin portal, phase Admin 07 (Doc/Migration/Admin/07-Ticketing): the legacy TroubleTicketingView.aspx on the
    /// existing trouble_ticket table of admin_portal (D-07.2). Every method first checks its own right of the Reply Ticket page
    /// (Ticketing.ReplyTicket, ADR-016) on the server. The legacy rules are kept: a reply is a new row whose subject is the reply prefix and the
    /// ticket's subject; only the poster may edit or delete a post, and not when its ticket is completed (D-07.3). No mail, no attachments (D-07.4).
    /// </summary>
    /// <param name="repository">The tickets of admin_portal.</param>
    /// <param name="accessRight">The server-side access check.</param>
    /// <param name="userContext">The signed-in user (logs).</param>
    /// <param name="timeProvider">The clock of the posted date.</param>
    /// <param name="logger">The logger.</param>
    public class TicketService(ITicketRepository repository, IAccessRightService accessRight, UserContextData userContext, TimeProvider timeProvider, ILogger<TicketService> logger): ITicketService
    {
        #region GET Methods

        /// <summary>
        /// Lists one page of tickets with their replies.
        /// </summary>
        /// <remarks>
        /// Purpose: The Reply Ticket list (legacy ticket cards).
        /// Request Flow: TicketController.GetTickets() -> TicketService.GetTicketsAsync() -> IAccessRightService, ITicketRepository.GetTicketsAsync().
        /// Validation Details: TicketListQueryDTOValidator (paging, filter lengths, status 1 to 4).
        /// Business Logic: Right Ticketing.ReplyTicket/View. Newest first, as the legacy; paged on the server (D-07.5).
        /// Repository Interaction: ITicketRepository.GetTicketsAsync().
        /// Response Details: 200 with PagedResult of TicketResult; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The page, search and filters.</param>
        /// <returns>The ResultArgs with the page.</returns>
        public async Task<ResultArgs> GetTicketsAsync(TicketListQueryDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.ViewRight);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = await repository.GetTicketsAsync(input);
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AdministrationLogMessages.OperationFailed, nameof(GetTicketsAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Lists the head offices that have posted a ticket.
        /// </summary>
        /// <remarks>
        /// Purpose: The head office filter of the list.
        /// Request Flow: TicketController.GetTicketHeadOffices() -> TicketService.GetTicketHeadOfficesAsync() -> IAccessRightService,
        /// ITicketRepository.GetHeadOfficesAsync().
        /// Validation Details: None (no input).
        /// Business Logic: Right Ticketing.ReplyTicket/View.
        /// Repository Interaction: ITicketRepository.GetHeadOfficesAsync().
        /// Response Details: 200 with the list of TicketHeadOfficeResult; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <returns>The ResultArgs with the head offices.</returns>
        public async Task<ResultArgs> GetTicketHeadOfficesAsync()
        {
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.ViewRight);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = await repository.GetHeadOfficesAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AdministrationLogMessages.OperationFailed, nameof(GetTicketHeadOfficesAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Reads one ticket with its replies.
        /// </summary>
        /// <remarks>
        /// Purpose: The Ticket Details page (the thread, the status buttons and the reply form).
        /// Request Flow: TicketController.GetTicketById() -> TicketService.GetTicketByIdAsync() -> IAccessRightService,
        /// ITicketRepository.GetTicketByIdAsync().
        /// Validation Details: TicketIdDTOValidator (a positive identifier).
        /// Business Logic: Right Ticketing.ReplyTicket/View. The identifier of a reply is not a ticket (404).
        /// Repository Interaction: ITicketRepository.GetTicketByIdAsync().
        /// Response Details: 200 with TicketResult; 404 TicketNotFound; 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The ticket identifier.</param>
        /// <returns>The ResultArgs with the ticket.</returns>
        public async Task<ResultArgs> GetTicketByIdAsync(TicketIdDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.ViewRight);
                if (access.StatusCode != ErrorCodes.Success)
                {
                    return access;
                }

                var ticket = await repository.GetTicketByIdAsync(input.TicketId);
                result.StatusCode = ticket is null ? ErrorCodes.NotFound : ErrorCodes.Success;
                result.StatusMessage = ticket is null ? AdministrationMessages.TicketNotFound : ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = ticket;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AdministrationLogMessages.OperationFailed, nameof(GetTicketByIdAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Saves a reply to a ticket.
        /// </summary>
        /// <remarks>
        /// Purpose: The Reply popup of the legacy page (btnReply_Click, then btnSave_Click).
        /// Request Flow: TicketController.SaveReply() -> TicketService.SaveReplyAsync() -> IAccessRightService, ITicketRepository.GetTicketStateAsync(),
        /// AddTicketAsync().
        /// Validation Details: TicketReplyDTOValidator (a positive ticket, a description of at most 1000 characters).
        /// Business Logic: Right Ticketing.ReplyTicket/Reply. The ticket must exist and not be a reply (404). As the legacy: a new row with
        /// REPLIED_TICKET_ID the ticket, SUBJECT the reply prefix and the ticket's subject (cut to the column's 250 characters, where the legacy
        /// failed), the trimmed text, PRIORITY High (the dropdown's first value), STATUS 0, POSTED_DATE and COMPLETED_DATE now, and the poster's
        /// USER_ID, USER_NAME and codes from the session (UserContextData). A reply is allowed whatever the ticket's status, as in the legacy page. No mail
        /// is sent (D-07.4).
        /// Repository Interaction: ITicketRepository.GetTicketStateAsync(), AddTicketAsync().
        /// Response Details: 201 SavedSuccessfully; 404 TicketNotFound; 400 (validator); 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The ticket and the reply text.</param>
        /// <returns>The ResultArgs of the save.</returns>
        public async Task<ResultArgs> SaveReplyAsync(TicketReplyDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.ReplyRight);
                if (access.ResultData is not UserDetails caller)
                {
                    return access;
                }

                var ticket = await repository.GetTicketStateAsync(input.TicketId);
                if (ticket is null || ticket.RepliedTicketId != TicketCodes.NoParentTicket)
                {
                    result.StatusCode = ErrorCodes.NotFound;
                    result.StatusMessage = AdministrationMessages.TicketNotFound;
                    return result;
                }

                await repository.AddTicketAsync(new TicketSaveDTO
                {
                    RepliedTicketId = ticket.TicketId,
                    HeadOfficeCode = ConversionHelper.LimitText(caller.HeadOfficeCode, TicketColumnLengths.HeadOfficeCode) ?? string.Empty,
                    BranchOfficeCode = ConversionHelper.LimitText(caller.BranchCode, TicketColumnLengths.BranchOfficeCode) ?? string.Empty,
                    Subject = ConversionHelper.LimitText(TicketLimits.ReplyPrefix + ticket.Subject, TicketColumnLengths.Subject) ?? string.Empty,
                    Description = (input.Description ?? string.Empty).Trim(),
                    Priority = TicketCodes.PriorityHigh,
                    PostedDate = timeProvider.GetLocalNow().DateTime,
                    PostedBy = caller.UserId,
                    UserName = ConversionHelper.LimitText(caller.UserName, TicketColumnLengths.UserName) ?? string.Empty,
                    Status = TicketCodes.ReplyStatus,
                });
                AppLogger.LogInformation(logger, null, AdministrationLogMessages.ReplySaved, ticket.TicketId, caller.UserId);
                result.StatusCode = ErrorCodes.Created;
                result.StatusMessage = ErrorMessages.SavedSuccessfully;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AdministrationLogMessages.OperationFailed, nameof(SaveReplyAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Changes the status of a ticket.
        /// </summary>
        /// <remarks>
        /// Purpose: The Complete, In Progress and Clarification buttons of the legacy page.
        /// Request Flow: TicketController.UpdateTicketStatus() -> TicketService.UpdateTicketStatusAsync() -> IAccessRightService,
        /// ITicketRepository.GetTicketStateAsync(), UpdateTicketStatusAsync().
        /// Validation Details: TicketStatusDTOValidator (a positive ticket; status 2, 3 or 4).
        /// Business Logic: Right Ticketing.ReplyTicket/Status. The ticket must exist and not be a reply (404).
        /// Repository Interaction: ITicketRepository.GetTicketStateAsync(), UpdateTicketStatusAsync().
        /// Response Details: 200 StatusUpdated; 404 TicketNotFound; 400 (validator); 401; 403; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The ticket and its new status.</param>
        /// <returns>The ResultArgs of the change.</returns>
        public async Task<ResultArgs> UpdateTicketStatusAsync(TicketStatusDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.StatusRight);
                if (access.ResultData is not UserDetails caller)
                {
                    return access;
                }

                var ticket = await repository.GetTicketStateAsync(input.TicketId);
                if (ticket is null || ticket.RepliedTicketId != TicketCodes.NoParentTicket)
                {
                    result.StatusCode = ErrorCodes.NotFound;
                    result.StatusMessage = AdministrationMessages.TicketNotFound;
                    return result;
                }

                await repository.UpdateTicketStatusAsync(input);
                AppLogger.LogInformation(logger, null, AdministrationLogMessages.StatusUpdated, input.TicketId, input.Status, caller.UserId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = AdministrationMessages.StatusUpdated;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AdministrationLogMessages.OperationFailed, nameof(UpdateTicketStatusAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Edits a ticket or reply the signed-in user posted.
        /// </summary>
        /// <remarks>
        /// Purpose: The Edit popup of the legacy page (btnEdit_Click, then btnSave_Click with the ticket identifier).
        /// Request Flow: TicketController.UpdateTicket() -> TicketService.UpdateTicketAsync() -> IAccessRightService,
        /// ITicketRepository.GetTicketStateAsync(), UpdateTicketAsync().
        /// Validation Details: TicketUpdateDTOValidator (a positive identifier, a subject of at most 250 and a description of at most 1000 characters).
        /// Business Logic: Right Ticketing.ReplyTicket/Edit. The row must exist (404); only its poster may edit it (403 NotThePoster, D-07.3); not
        /// when its ticket is completed (422 TicketCompleted, the legacy page hid the button). The existing update rewrites the row as the legacy
        /// did: the new subject and text, the poster's codes and name, POSTED_DATE and COMPLETED_DATE now; the parent and the priority are kept
        /// from the row (the legacy passed its form values; reported).
        /// Repository Interaction: ITicketRepository.GetTicketStateAsync(), UpdateTicketAsync().
        /// Response Details: 200 UpdatedSuccessfully; 404; 403; 422; 400 (validator); 401; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The post and its new subject and text.</param>
        /// <returns>The ResultArgs of the edit.</returns>
        public async Task<ResultArgs> UpdateTicketAsync(TicketUpdateDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.EditRight);
                if (access.ResultData is not UserDetails caller)
                {
                    return access;
                }

                var post = await repository.GetTicketStateAsync(input.TicketId);
                if (post is null || post.PostedBy != caller.UserId || post.TicketStatus == TicketCodes.StatusCompleted)
                {
                    result.StatusCode = post is null ? ErrorCodes.NotFound : post.PostedBy != caller.UserId ? ErrorCodes.Forbidden : ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = post is null ? AdministrationMessages.TicketNotFound : post.PostedBy != caller.UserId ? AdministrationMessages.NotThePoster : AdministrationMessages.TicketCompleted;
                    AppLogger.LogWarning(logger, null, AdministrationLogMessages.ChangeRefused, input.TicketId, caller.UserId);
                    return result;
                }

                await repository.UpdateTicketAsync(new TicketSaveDTO
                {
                    TicketId = post.TicketId,
                    RepliedTicketId = post.RepliedTicketId,
                    HeadOfficeCode = ConversionHelper.LimitText(caller.HeadOfficeCode, TicketColumnLengths.HeadOfficeCode) ?? string.Empty,
                    BranchOfficeCode = ConversionHelper.LimitText(caller.BranchCode, TicketColumnLengths.BranchOfficeCode) ?? string.Empty,
                    Subject = (input.Subject ?? string.Empty).Trim(),
                    Description = (input.Description ?? string.Empty).Trim(),
                    Priority = post.Priority,
                    PostedDate = timeProvider.GetLocalNow().DateTime,
                    PostedBy = caller.UserId,
                    UserName = ConversionHelper.LimitText(caller.UserName, TicketColumnLengths.UserName) ?? string.Empty,
                    Status = post.Status,
                });
                AppLogger.LogInformation(logger, null, AdministrationLogMessages.TicketUpdated, input.TicketId, caller.UserId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.UpdatedSuccessfully;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AdministrationLogMessages.OperationFailed, nameof(UpdateTicketAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes a ticket or reply the signed-in user posted.
        /// </summary>
        /// <remarks>
        /// Purpose: The Delete button of the legacy page (btnDelete_Click).
        /// Request Flow: TicketController.DeleteTicket() -> TicketService.DeleteTicketAsync() -> IAccessRightService,
        /// ITicketRepository.GetTicketStateAsync(), DeleteTicketAsync().
        /// Validation Details: TicketIdDTOValidator (a positive identifier).
        /// Business Logic: Right Ticketing.ReplyTicket/Delete. The row must exist (404); only its poster may delete it (403 NotThePoster, D-07.3);
        /// not when its ticket is completed (422 TicketCompleted). The existing delete removes the row only, as the legacy did.
        /// Repository Interaction: ITicketRepository.GetTicketStateAsync(), DeleteTicketAsync().
        /// Response Details: 200 DeleteSuccess; 404; 403; 422; 400 (validator); 401; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The post identifier.</param>
        /// <returns>The ResultArgs of the delete.</returns>
        public async Task<ResultArgs> DeleteTicketAsync(TicketIdDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var access = await accessRight.CheckRightAsync(TicketLimits.ReplyTicketMenu, TicketLimits.DeleteRight);
                if (access.ResultData is not UserDetails caller)
                {
                    return access;
                }

                var post = await repository.GetTicketStateAsync(input.TicketId);
                if (post is null || post.PostedBy != caller.UserId || post.TicketStatus == TicketCodes.StatusCompleted)
                {
                    result.StatusCode = post is null ? ErrorCodes.NotFound : post.PostedBy != caller.UserId ? ErrorCodes.Forbidden : ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = post is null ? AdministrationMessages.TicketNotFound : post.PostedBy != caller.UserId ? AdministrationMessages.NotThePoster : AdministrationMessages.TicketCompleted;
                    AppLogger.LogWarning(logger, null, AdministrationLogMessages.ChangeRefused, input.TicketId, caller.UserId);
                    return result;
                }

                await repository.DeleteTicketAsync(post.TicketId);
                AppLogger.LogInformation(logger, null, AdministrationLogMessages.TicketDeleted, input.TicketId, caller.UserId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DeleteSuccess;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AdministrationLogMessages.OperationFailed, nameof(DeleteTicketAsync), userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion DELETE Methods
    }
}
