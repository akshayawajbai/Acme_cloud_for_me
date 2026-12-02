namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// The database of a head office as the existing HeadOffice.FetchDatabase query returns it, without its credential columns (ADR-020).
    /// </summary>
    public class HeadOfficeDatabaseResult: HeadOfficeCodeResult
    {
        /// <summary>Gets or sets head_office.DB_NAME: the name of the head office's own database.</summary>
        public string? DbName { get; set; }
    }
}
