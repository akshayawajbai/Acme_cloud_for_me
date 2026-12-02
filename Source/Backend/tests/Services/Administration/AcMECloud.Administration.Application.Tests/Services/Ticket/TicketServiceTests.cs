namespace AcMECloud.Administration.Application.Tests.Services.Ticket
{
    /// <summary>
    /// Tests for <see cref="TicketService"/> (phase Admin 07): each method checks its own right; a reply is a new row posted by the caller with the
    /// legacy subject, priority and status; the status changes a ticket only; only the poster may edit or delete a post, and not when its ticket
    /// is completed (D-07.3); an exception answers 500.
    /// </summary>
    public sealed class TicketServiceTests
    {
        private const int AdminUserId = 1;
        private const int ClerkUserId = 2;
        private const int ClerkRoleId = 10;
        private const int BranchUserId = 50;
        private const int OpenTicketId = 100;
        private const int CompletedTicketId = 101;
        private const int AdminReplyId = 102;
        private const int BranchReplyId = 103;
        private const int ReplyOnCompletedId = 104;

        private readonly FakeAccessRightRepository _access = new();
        private readonly FakeTicketRepository _tickets = new();

        /// <summary>
        /// Seeds an Admin and a clerk, an open and a completed ticket of a branch, and replies.
        /// </summary>
        public TicketServiceTests()
        {
            _access.AddCaller(AdminUserId, TicketLimits.AdminRoleId);
            _access.AddCaller(ClerkUserId, ClerkRoleId);
            _tickets.AddTicket(OpenTicketId, BranchUserId, TicketCodes.StatusPosted);
            _tickets.AddTicket(CompletedTicketId, BranchUserId, TicketCodes.StatusCompleted);
            _tickets.AddReply(AdminReplyId, OpenTicketId, AdminUserId);
            _tickets.AddReply(BranchReplyId, OpenTicketId, BranchUserId);
            _tickets.AddReply(ReplyOnCompletedId, CompletedTicketId, AdminUserId);
        }

        /// <summary>
        /// Creates the service for a signed-in user.
        /// </summary>
        private TicketService CreateService(int signedInUserId)
        {
            var userContext = _access.Session(signedInUserId);
            var accessRight = new AccessRightService(_access, userContext, NullLogger<AccessRightService>.Instance);
            return new TicketService(_tickets, accessRight, userContext, new FakeTimeProvider(), NullLogger<TicketService>.Instance);
        }

        [Fact]
        public async Task GetTicketsAsync_Admin_Returns200WithThePage()
        {
            var query = new TicketListQueryDTO { PageNumber = 1, PageSize = 10, Status = TicketCodes.StatusPosted };
            var result = await CreateService(AdminUserId).GetTicketsAsync(query);
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(2, Assert.IsType<PagedResult<TicketResult>>(result.ResultData).TotalCount);
            Assert.Same(query, _tickets.LastQuery);
        }

        [Fact]
        public async Task GetTicketsAsync_RoleWithoutView_Returns403()
        {
            var result = await CreateService(ClerkUserId).GetTicketsAsync(new TicketListQueryDTO());
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, result.StatusMessage);
            Assert.Null(_tickets.LastQuery);
        }

        [Fact]
        public async Task GetTicketsAsync_NotSignedIn_Returns401()
        {
            var result = await CreateService(0).GetTicketsAsync(new TicketListQueryDTO());
            Assert.Equal(ErrorCodes.UnAuthorized, result.StatusCode);
            Assert.Equal(ErrorMessages.UnAuthorized, result.StatusMessage);
        }

        [Fact]
        public async Task GetTicketsAsync_RepositoryThrows_Returns500()
        {
            _tickets.Throws = true;
            var result = await CreateService(AdminUserId).GetTicketsAsync(new TicketListQueryDTO());
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task GetTicketHeadOfficesAsync_RoleWithView_Returns200()
        {
            _access.Grant(ClerkRoleId, TicketLimits.ReplyTicketMenu, TicketLimits.ViewRight);
            var result = await CreateService(ClerkUserId).GetTicketHeadOfficesAsync();
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Single(Assert.IsType<List<TicketHeadOfficeResult>>(result.ResultData));
        }

        [Theory]
        [InlineData(OpenTicketId, ErrorCodes.Success)]
        [InlineData(AdminReplyId, ErrorCodes.NotFound)]
        [InlineData(999, ErrorCodes.NotFound)]
        public async Task GetTicketByIdAsync_AnswersTheTicketOr404(int ticketId, int expected)
        {
            var result = await CreateService(AdminUserId).GetTicketByIdAsync(new TicketIdDTO { TicketId = ticketId });
            Assert.Equal(expected, result.StatusCode);
            Assert.Equal(expected == ErrorCodes.Success ? ErrorMessages.DataRetrievedSuccessfully : AdministrationMessages.TicketNotFound, result.StatusMessage);
        }

        [Fact]
        public async Task SaveReplyAsync_Admin_InsertsTheLegacyReplyRow()
        {
            var result = await CreateService(AdminUserId).SaveReplyAsync(new TicketReplyDTO { TicketId = OpenTicketId, Description = "  Fixed.  " });
            Assert.Equal(ErrorCodes.Created, result.StatusCode);
            Assert.Equal(ErrorMessages.SavedSuccessfully, result.StatusMessage);
            var row = Assert.Single(_tickets.Added);
            Assert.Equal(OpenTicketId, row.RepliedTicketId);
            Assert.Equal("Re: Subject 100", row.Subject);
            Assert.Equal("Fixed.", row.Description);
            Assert.Equal(TicketCodes.PriorityHigh, row.Priority);
            Assert.Equal(TicketCodes.ReplyStatus, row.Status);
            Assert.Equal(AdminUserId, row.PostedBy);
            Assert.Equal("user1", row.UserName);
            Assert.Equal("portal", row.HeadOfficeCode);
            Assert.Equal(FakeTimeProvider.Now.DateTime, row.PostedDate);
        }

        [Fact]
        public async Task SaveReplyAsync_LongSubject_IsCutToTheColumn()
        {
            _tickets.Rows[OpenTicketId].Subject = new string('s', TicketColumnLengths.Subject);
            await CreateService(AdminUserId).SaveReplyAsync(new TicketReplyDTO { TicketId = OpenTicketId, Description = "Text" });
            Assert.Equal(TicketColumnLengths.Subject, Assert.Single(_tickets.Added).Subject.Length);
        }

        [Fact]
        public async Task SaveReplyAsync_CompletedTicket_IsAllowedAsInTheLegacy()
        {
            var result = await CreateService(AdminUserId).SaveReplyAsync(new TicketReplyDTO { TicketId = CompletedTicketId, Description = "Text" });
            Assert.Equal(ErrorCodes.Created, result.StatusCode);
        }

        [Theory]
        [InlineData(AdminReplyId)]
        [InlineData(999)]
        public async Task SaveReplyAsync_ReplyOrUnknown_Returns404(int ticketId)
        {
            var result = await CreateService(AdminUserId).SaveReplyAsync(new TicketReplyDTO { TicketId = ticketId, Description = "Text" });
            Assert.Equal(ErrorCodes.NotFound, result.StatusCode);
            Assert.Equal(AdministrationMessages.TicketNotFound, result.StatusMessage);
            Assert.Empty(_tickets.Added);
        }

        [Fact]
        public async Task SaveReplyAsync_RoleWithViewOnly_Returns403()
        {
            _access.Grant(ClerkRoleId, TicketLimits.ReplyTicketMenu, TicketLimits.ViewRight);
            var result = await CreateService(ClerkUserId).SaveReplyAsync(new TicketReplyDTO { TicketId = OpenTicketId, Description = "Text" });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, result.StatusMessage);
            Assert.Empty(_tickets.Added);
        }

        [Fact]
        public async Task UpdateTicketStatusAsync_Ticket_ChangesTheStatus()
        {
            var input = new TicketStatusDTO { TicketId = OpenTicketId, Status = TicketCodes.StatusInProgress };
            var result = await CreateService(AdminUserId).UpdateTicketStatusAsync(input);
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(AdministrationMessages.StatusUpdated, result.StatusMessage);
            Assert.Same(input, Assert.Single(_tickets.StatusChanges));
        }

        [Fact]
        public async Task UpdateTicketStatusAsync_Reply_Returns404()
        {
            var result = await CreateService(AdminUserId).UpdateTicketStatusAsync(new TicketStatusDTO { TicketId = AdminReplyId, Status = TicketCodes.StatusCompleted });
            Assert.Equal(ErrorCodes.NotFound, result.StatusCode);
            Assert.Equal(AdministrationMessages.TicketNotFound, result.StatusMessage);
            Assert.Empty(_tickets.StatusChanges);
        }

        [Fact]
        public async Task UpdateTicketStatusAsync_RoleWithoutStatus_Returns403()
        {
            _access.Grant(ClerkRoleId, TicketLimits.ReplyTicketMenu, TicketLimits.ReplyRight);
            var result = await CreateService(ClerkUserId).UpdateTicketStatusAsync(new TicketStatusDTO { TicketId = OpenTicketId, Status = TicketCodes.StatusCompleted });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, result.StatusMessage);
        }

        [Fact]
        public async Task UpdateTicketAsync_OwnReply_RewritesTheRowKeepingParentAndPriority()
        {
            var result = await CreateService(AdminUserId).UpdateTicketAsync(new TicketUpdateDTO { TicketId = AdminReplyId, Subject = " New ", Description = " Text " });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(ErrorMessages.UpdatedSuccessfully, result.StatusMessage);
            var row = Assert.Single(_tickets.Updated);
            Assert.Equal(AdminReplyId, row.TicketId);
            Assert.Equal(OpenTicketId, row.RepliedTicketId);
            Assert.Equal(1, row.Priority);
            Assert.Equal("New", row.Subject);
            Assert.Equal("Text", row.Description);
            Assert.Equal(AdminUserId, row.PostedBy);
        }

        [Fact]
        public async Task UpdateTicketAsync_SomeoneElsesPost_Returns403EvenForTheAdmin()
        {
            var result = await CreateService(AdminUserId).UpdateTicketAsync(new TicketUpdateDTO { TicketId = BranchReplyId, Subject = "S", Description = "D" });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(AdministrationMessages.NotThePoster, result.StatusMessage);
            Assert.Empty(_tickets.Updated);
        }

        [Fact]
        public async Task UpdateTicketAsync_PostOfACompletedTicket_Returns422()
        {
            var result = await CreateService(AdminUserId).UpdateTicketAsync(new TicketUpdateDTO { TicketId = ReplyOnCompletedId, Subject = "S", Description = "D" });
            Assert.Equal(ErrorCodes.UnprocessableEntity, result.StatusCode);
            Assert.Equal(AdministrationMessages.TicketCompleted, result.StatusMessage);
            Assert.Empty(_tickets.Updated);
        }

        [Fact]
        public async Task UpdateTicketAsync_Unknown_Returns404()
        {
            var result = await CreateService(AdminUserId).UpdateTicketAsync(new TicketUpdateDTO { TicketId = 999, Subject = "S", Description = "D" });
            Assert.Equal(ErrorCodes.NotFound, result.StatusCode);
            Assert.Equal(AdministrationMessages.TicketNotFound, result.StatusMessage);
        }

        [Fact]
        public async Task DeleteTicketAsync_OwnReply_DeletesIt()
        {
            var result = await CreateService(AdminUserId).DeleteTicketAsync(new TicketIdDTO { TicketId = AdminReplyId });
            Assert.Equal(ErrorCodes.Success, result.StatusCode);
            Assert.Equal(ErrorMessages.DeleteSuccess, result.StatusMessage);
            Assert.Equal([AdminReplyId], _tickets.Deleted);
        }

        [Theory]
        [InlineData(BranchReplyId, ErrorCodes.Forbidden)]
        [InlineData(OpenTicketId, ErrorCodes.Forbidden)]
        [InlineData(ReplyOnCompletedId, ErrorCodes.UnprocessableEntity)]
        [InlineData(999, ErrorCodes.NotFound)]
        public async Task DeleteTicketAsync_NotAllowed_DeletesNothing(int ticketId, int expected)
        {
            var result = await CreateService(AdminUserId).DeleteTicketAsync(new TicketIdDTO { TicketId = ticketId });
            Assert.Equal(expected, result.StatusCode);
            Assert.Empty(_tickets.Deleted);
        }

        [Fact]
        public async Task GetTicketHeadOfficesAsync_RepositoryThrows_Returns500()
        {
            _tickets.Throws = true;
            var result = await CreateService(AdminUserId).GetTicketHeadOfficesAsync();
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task GetTicketByIdAsync_RepositoryThrows_Returns500()
        {
            _tickets.Throws = true;
            var result = await CreateService(AdminUserId).GetTicketByIdAsync(new TicketIdDTO { TicketId = OpenTicketId });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task SaveReplyAsync_RepositoryThrows_Returns500()
        {
            _tickets.Throws = true;
            var result = await CreateService(AdminUserId).SaveReplyAsync(new TicketReplyDTO { TicketId = OpenTicketId, Description = "Text" });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
            Assert.Empty(_tickets.Added);
        }

        [Fact]
        public async Task UpdateTicketStatusAsync_RepositoryThrows_Returns500()
        {
            _tickets.Throws = true;
            var result = await CreateService(AdminUserId).UpdateTicketStatusAsync(new TicketStatusDTO { TicketId = OpenTicketId, Status = TicketCodes.StatusCompleted });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task UpdateTicketAsync_RepositoryThrows_Returns500()
        {
            _tickets.Throws = true;
            var result = await CreateService(AdminUserId).UpdateTicketAsync(new TicketUpdateDTO { TicketId = AdminReplyId, Subject = "S", Description = "D" });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
        }

        [Fact]
        public async Task DeleteTicketAsync_RepositoryThrows_Returns500()
        {
            _tickets.Throws = true;
            var result = await CreateService(AdminUserId).DeleteTicketAsync(new TicketIdDTO { TicketId = AdminReplyId });
            Assert.Equal(ErrorCodes.InternalServerError, result.StatusCode);
            Assert.Equal(ErrorMessages.InternalServerError, result.StatusMessage);
            Assert.Empty(_tickets.Deleted);
        }

        [Fact]
        public async Task DeleteTicketAsync_RoleWithoutDelete_Returns403()
        {
            var result = await CreateService(ClerkUserId).DeleteTicketAsync(new TicketIdDTO { TicketId = AdminReplyId });
            Assert.Equal(ErrorCodes.Forbidden, result.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, result.StatusMessage);
        }
    }
}
