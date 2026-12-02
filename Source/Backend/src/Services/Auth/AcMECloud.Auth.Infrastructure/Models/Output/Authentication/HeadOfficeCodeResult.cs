namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// The column of the existing head-office read (QueryText.HeadOfficeFetchByCode) the sign-in needs: whether the code is a head office.
    /// </summary>
    public class HeadOfficeCodeResult
    {
        /// <summary>Gets or sets head_office.HEAD_OFFICE_CODE.</summary>
        public string HeadOfficeCode { get; set; } = string.Empty;
    }
}
