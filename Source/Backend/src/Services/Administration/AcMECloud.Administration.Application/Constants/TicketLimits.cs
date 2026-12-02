namespace AcMECloud.Administration.Application.Constants
{
    /// <summary>
    /// Fixed values of the Reply Ticket rules (phase Admin 07): the menu and right codes the endpoints are checked against (ADR-016, seeded by
    /// Source/Database/admin_portal/001-acme-menu.sql), the Admin role, the reply prefix of the legacy page and the input limits of the validators
    /// (the trouble_ticket column lengths).
    /// </summary>
    public static class TicketLimits
    {
        /// <summary>acme_menu.MENU_CODE of the Reply Ticket page.</summary>
        public const string ReplyTicketMenu = "Ticketing.ReplyTicket";

        /// <summary>The right of opening the page: the list, the details and the head office filter.</summary>
        public const string ViewRight = "View";

        /// <summary>The right of replying to a ticket.</summary>
        public const string ReplyRight = "Reply";

        /// <summary>The right of changing a ticket's status (Complete, In Progress, Clarification).</summary>
        public const string StatusRight = "Status";

        /// <summary>The right of editing one's own ticket or reply.</summary>
        public const string EditRight = "Edit";

        /// <summary>The right of deleting one's own ticket or reply.</summary>
        public const string DeleteRight = "Delete";

        /// <summary>The legacy Admin role (user_role.USERROLE_ID 1), which holds every right.</summary>
        public const int AdminRoleId = 1;

        /// <summary>The prefix of a reply's subject (legacy MessageCatalog.Message.TroubleTicket.ReplyPrefix, followed by the ticket's subject).</summary>
        public const string ReplyPrefix = "Re: ";

        /// <summary>Longest head office filter (trouble_ticket.HEAD_OFFICE_CODE).</summary>
        public const int HeadOfficeCodeMaxLength = TicketColumnLengths.HeadOfficeCode;

        /// <summary>Longest branch office filter (trouble_ticket.BRANCH_OFFICE_CODE).</summary>
        public const int BranchOfficeCodeMaxLength = TicketColumnLengths.BranchOfficeCode;

        /// <summary>Longest subject (trouble_ticket.SUBJECT).</summary>
        public const int SubjectMaxLength = TicketColumnLengths.Subject;

        /// <summary>Longest description (trouble_ticket.DESCRIPTION).</summary>
        public const int DescriptionMaxLength = TicketColumnLengths.Description;
    }
}
