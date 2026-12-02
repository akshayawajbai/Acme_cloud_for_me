namespace AcMECloud.Auth.Infrastructure.Constants
{
    /// <summary>
    /// Lengths of the existing admin_portal columns the sign-in passes as parameters (the legacy admin_portal schema, checked 2026-11-26). Used
    /// for the Dapper parameter sizes (rule 0.28) and by AuthenticationLimits for the matching field limits.
    /// </summary>
    public static class SsoColumnLengths
    {
        /// <summary>user_info.USER_NAME (varchar 50).</summary>
        public const int UserName = 50;

        /// <summary>user_info.PASSWORD (varchar 250), the Base64 of the encrypted password.</summary>
        public const int Password = 250;

        /// <summary>head_office.HEAD_OFFICE_CODE (varchar 6).</summary>
        public const int HeadOfficeCode = 6;

        /// <summary>user_info.FIRSTNAME (varchar 50).</summary>
        public const int FirstName = 50;

        /// <summary>user_info.LASTNAME (varchar 50).</summary>
        public const int LastName = 50;

        /// <summary>user_info.ADDRESS (varchar 250).</summary>
        public const int Address = 250;

        /// <summary>user_info.CONTACT_NO (varchar 15).</summary>
        public const int ContactNo = 15;

        /// <summary>user_info.EMAIL_ID (varchar 250).</summary>
        public const int EmailId = 250;

        /// <summary>user_info.NOTES (varchar 250).</summary>
        public const int Notes = 250;

        /// <summary>user_info.PLACE (varchar 50).</summary>
        public const int Place = 50;

        /// <summary>user_info.CITY (varchar 50).</summary>
        public const int City = 50;

        /// <summary>user_info.COUNTRY_CODE (varchar 5).</summary>
        public const int CountryCode = 5;

        /// <summary>user_info.HEAD_OFFICE_CODE (varchar 7).</summary>
        public const int UserHeadOfficeCode = 7;

        /// <summary>user_info.BRANCH_CODE (varchar 15).</summary>
        public const int BranchCode = 15;

        /// <summary>user_role.USERROLE (varchar 50).</summary>
        public const int UserRole = 50;

        /// <summary>acme_menu.MENU_CODE (varchar 60, ADR-016).</summary>
        public const int MenuCode = 60;

        /// <summary>acme_menu_right.RIGHT_CODE (varchar 45, ADR-016).</summary>
        public const int RightCode = 45;
    }
}
