namespace AcMECloud.Administration.Infrastructure.Constants
{
    /// <summary>
    /// Column lengths of the existing tables of admin_portal the Administration service writes or filters on (trouble_ticket) and of AcMECloud's menu
    /// tables (ADR-016), used for the parameter sizes and the validators.
    /// </summary>
    public static class TicketColumnLengths
    {
        /// <summary>trouble_ticket.HEAD_OFFICE_CODE varchar(7).</summary>
        public const int HeadOfficeCode = 7;

        /// <summary>trouble_ticket.BRANCH_OFFICE_CODE varchar(14).</summary>
        public const int BranchOfficeCode = 14;

        /// <summary>trouble_ticket.SUBJECT varchar(250).</summary>
        public const int Subject = 250;

        /// <summary>trouble_ticket.DESCRIPTION varchar(1000).</summary>
        public const int Description = 1000;

        /// <summary>trouble_ticket.USER_NAME varchar(45).</summary>
        public const int UserName = 45;

        /// <summary>trouble_ticket.ATTACH_FILE_NAME varchar(100).</summary>
        public const int AttachFileName = 100;

        /// <summary>trouble_ticket.PHYSICAL_FILE_NAME varchar(45).</summary>
        public const int PhysicalFileName = 45;

        /// <summary>acme_menu.MENU_CODE varchar(60).</summary>
        public const int MenuCode = 60;

        /// <summary>acme_menu_right.RIGHT_CODE varchar(45).</summary>
        public const int RightCode = 45;
    }
}
