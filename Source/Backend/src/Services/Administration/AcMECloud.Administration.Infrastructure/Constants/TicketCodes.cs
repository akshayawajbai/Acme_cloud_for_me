namespace AcMECloud.Administration.Infrastructure.Constants
{
    /// <summary>
    /// Fixed values of the existing trouble_ticket table of admin_portal (legacy TroubleTicketStatus and the priority dropdown of
    /// TroubleTicketingView.aspx) and of AcMECloud's menu tables (ADR-016) the Reply Ticket page is checked against. Phase Admin 07.
    /// </summary>
    public static class TicketCodes
    {
        /// <summary>trouble_ticket.REPLIED_TICKET_ID of a ticket (a row that is not a reply).</summary>
        public const int NoParentTicket = 0;

        /// <summary>trouble_ticket.STATUS of a reply: the legacy page never set it on a reply.</summary>
        public const int ReplyStatus = 0;

        /// <summary>trouble_ticket.STATUS Posted (legacy TroubleTicketStatus.Posted).</summary>
        public const int StatusPosted = 1;

        /// <summary>trouble_ticket.STATUS Completed (legacy TroubleTicketStatus.Completed).</summary>
        public const int StatusCompleted = 2;

        /// <summary>trouble_ticket.STATUS In Progress (legacy TroubleTicketStatus.InPrograss).</summary>
        public const int StatusInProgress = 3;

        /// <summary>trouble_ticket.STATUS Clarification (legacy TroubleTicketStatus.Clarification).</summary>
        public const int StatusClarification = 4;

        /// <summary>trouble_ticket.PRIORITY High: the first value of the legacy priority dropdown, which a reply was saved with.</summary>
        public const int PriorityHigh = 1;

        /// <summary>trouble_ticket.ATTACH_FILE_NAME and PHYSICAL_FILE_NAME of a row without an attachment (D-07.4: no attachments).</summary>
        public const string NoAttachment = "";

        /// <summary>acme_menu.PORTAL of the admin portal.</summary>
        public const int AdminPortal = 0;

        /// <summary>The right code of opening a page: held when the page's effective access level is Read Only or Read/Write.</summary>
        public const string ViewRightCode = "View";
    }
}
