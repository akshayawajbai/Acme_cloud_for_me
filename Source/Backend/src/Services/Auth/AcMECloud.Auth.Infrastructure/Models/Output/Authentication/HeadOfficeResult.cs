namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// A registered head office as the existing HeadOffice.FetchByCode query returns it (admin_portal.head_office): the columns the head-office
    /// sign-in uses (ADR-020).
    /// </summary>
    public class HeadOfficeResult: HeadOfficeCodeResult
    {
        /// <summary>Gets or sets head_office.HEAD_OFFICE_NAME: the organization name the portal shows.</summary>
        public string? HeadOfficeName { get; set; }

        /// <summary>Gets or sets head_office.STATUS (HeadOfficeStatus: 1 Created, 2 Activated, 3 De-activated).</summary>
        public int? Status { get; set; }
    }
}
