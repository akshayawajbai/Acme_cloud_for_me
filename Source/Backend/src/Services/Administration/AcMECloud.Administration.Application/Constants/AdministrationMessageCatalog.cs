namespace AcMECloud.Administration.Application.Constants
{
    /// <summary>
    /// Service-specific status codes of the Administration microservice, in addition to the shared ErrorCodes. None yet: the Reply Ticket endpoints answer
    /// with the shared codes.
    /// </summary>
    public static class AdministrationErrorCodes
    {
    }

    /// <summary>
    /// User-facing messages of the Administration microservice (ResultArgs.StatusMessage), in Title Case. Phase Admin 07 (Reply Ticket).
    /// </summary>
    public static class AdministrationMessages
    {
        /// <summary>No ticket (or reply) has the identifier, or the identifier is a reply where a ticket is expected.</summary>
        public const string TicketNotFound = "Ticket Not Found.";

        /// <summary>The status of a ticket was changed.</summary>
        public const string StatusUpdated = "Status Updated Successfully.";

        /// <summary>Only the user who posted a ticket or reply may edit or delete it (D-07.3, the legacy rule).</summary>
        public const string NotThePoster = "Only The User Who Posted It Can Change It.";

        /// <summary>A post of a completed ticket cannot be edited or deleted (the legacy page hid the buttons).</summary>
        public const string TicketCompleted = "A Completed Ticket Cannot Be Changed.";

        /// <summary>The ticket identifier is not positive.</summary>
        public const string TicketIdInvalid = "Ticket Is Not Valid.";

        /// <summary>The subject is missing.</summary>
        public const string SubjectRequired = "Subject Is Required.";

        /// <summary>The subject is longer than trouble_ticket.SUBJECT.</summary>
        public const string SubjectTooLong = "Subject Must Be At Most 250 Characters.";

        /// <summary>The description is missing.</summary>
        public const string DescriptionRequired = "Description Is Required.";

        /// <summary>The description is longer than trouble_ticket.DESCRIPTION.</summary>
        public const string DescriptionTooLong = "Description Must Be At Most 1000 Characters.";

        /// <summary>The new status is not Completed, In Progress or Clarification (or, as a filter, not 1 to 4).</summary>
        public const string StatusInvalid = "Status Is Not Valid.";

        /// <summary>The head office filter is longer than trouble_ticket.HEAD_OFFICE_CODE.</summary>
        public const string HeadOfficeCodeInvalid = "Head Office Is Not Valid.";

        /// <summary>The branch office filter is longer than trouble_ticket.BRANCH_OFFICE_CODE.</summary>
        public const string BranchOfficeCodeInvalid = "Branch Office Is Not Valid.";
    }

    /// <summary>
    /// Log templates of the Administration microservice. They carry identifiers only, never a subject or a description.
    /// </summary>
    public static class AdministrationLogMessages
    {
        /// <summary>An endpoint failed with an exception.</summary>
        public const string OperationFailed = "Ticket operation {Operation} failed for user {UserId}";

        /// <summary>The caller has no valid token or no session user.</summary>
        public const string CallerRefused = "Request of user {UserId} refused: not signed in";

        /// <summary>A token of another portal than Admin called an Administration endpoint (ADR-021).</summary>
        public const string PortalRefused = "Request of user {UserId} refused: portal {Portal} is not the admin portal";

        /// <summary>The caller's role does not hold the right.</summary>
        public const string AccessRefused = "User {UserId} with role {RoleId} refused {MenuCode}/{RightCode}";

        /// <summary>A reply was posted.</summary>
        public const string ReplySaved = "Reply posted on ticket {TicketId} by user {UserId}";

        /// <summary>The status of a ticket was changed.</summary>
        public const string StatusUpdated = "Ticket {TicketId} set to status {Status} by user {UserId}";

        /// <summary>A ticket or reply was edited.</summary>
        public const string TicketUpdated = "Ticket {TicketId} updated by user {UserId}";

        /// <summary>A ticket or reply was deleted.</summary>
        public const string TicketDeleted = "Ticket {TicketId} deleted by user {UserId}";

        /// <summary>A user tried to edit or delete a post of another user, or of a completed ticket.</summary>
        public const string ChangeRefused = "Change of ticket {TicketId} refused for user {UserId}";
    }
}
