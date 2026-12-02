namespace AcMECloud.Administration.API.Constants
{
    /// <summary>
    /// Swagger text of the Administration microservice. The controller description is used in <c>[SwaggerTag(...)]</c> on the controller; the operation
    /// summary and description are used in <c>[SwaggerOperation(Summary = ..., Description = ...)]</c> on every action, in pairs named after the
    /// action: <c>{Action}Summary</c> (a few words) and <c>{Action}Description</c> (one sentence).
    /// </summary>
    public static class AdministrationSwaggerOperationDocs
    {
        /// <summary>Text shown under the Ticket controller on the Swagger and Scalar pages.</summary>
        public const string TicketControllerDescription = "Reply Ticket of the admin portal (phase Admin 07): the tickets posted by head offices and branches, their replies, the reply, the status change and the edit and delete of one's own posts. Every action checks its right of Ticketing.ReplyTicket.";

        /// <summary>Summary of Ticket/GetTickets.</summary>
        public const string GetTicketsSummary = "List tickets";

        /// <summary>Description of Ticket/GetTickets.</summary>
        public const string GetTicketsDescription = "Returns one page of tickets, newest first, with their replies, filtered by head office, branch office, status and search text (right View).";

        /// <summary>Summary of Ticket/GetTicketHeadOffices.</summary>
        public const string GetTicketHeadOfficesSummary = "List ticket head offices";

        /// <summary>Description of Ticket/GetTicketHeadOffices.</summary>
        public const string GetTicketHeadOfficesDescription = "Returns the head offices that have posted a ticket, for the head office filter (right View).";

        /// <summary>Summary of Ticket/GetTicketById.</summary>
        public const string GetTicketByIdSummary = "Get a ticket";

        /// <summary>Description of Ticket/GetTicketById.</summary>
        public const string GetTicketByIdDescription = "Returns one ticket with its replies; the identifier of a reply answers 404 (right View).";

        /// <summary>Summary of Ticket/SaveReply.</summary>
        public const string SaveReplySummary = "Reply to a ticket";

        /// <summary>Description of Ticket/SaveReply.</summary>
        public const string SaveReplyDescription = "Saves a reply as a new row whose subject is the reply prefix and the ticket's subject, posted by the signed-in user (right Reply).";

        /// <summary>Summary of Ticket/UpdateTicketStatus.</summary>
        public const string UpdateTicketStatusSummary = "Change a ticket's status";

        /// <summary>Description of Ticket/UpdateTicketStatus.</summary>
        public const string UpdateTicketStatusDescription = "Sets a ticket to Completed (2), In Progress (3) or Clarification (4) (right Status).";

        /// <summary>Summary of Ticket/UpdateTicket.</summary>
        public const string UpdateTicketSummary = "Edit one's own post";

        /// <summary>Description of Ticket/UpdateTicket.</summary>
        public const string UpdateTicketDescription = "Changes the subject and text of a ticket or reply the signed-in user posted, unless its ticket is completed (right Edit).";

        /// <summary>Summary of Ticket/DeleteTicket.</summary>
        public const string DeleteTicketSummary = "Delete one's own post";

        /// <summary>Description of Ticket/DeleteTicket.</summary>
        public const string DeleteTicketDescription = "Deletes a ticket or reply the signed-in user posted, unless its ticket is completed (right Delete).";
    }
}
