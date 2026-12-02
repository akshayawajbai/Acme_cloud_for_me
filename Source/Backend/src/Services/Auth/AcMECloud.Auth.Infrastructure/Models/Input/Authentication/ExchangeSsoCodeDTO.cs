namespace AcMECloud.Auth.Infrastructure.Models.Input.Authentication
{
    /// <summary>
    /// Input DTO of Authentication/ExchangeSsoCode: the one-time code of the SSO hand-off and the portal that redeems it.
    /// </summary>
    public class ExchangeSsoCodeDTO
    {
        /// <summary>
        /// Gets or sets the one-time code the sign-in issued.
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the portal that redeems the code: "Admin", "HeadOffice" or "BranchOffice"; a code issued for another portal is refused.
        /// </summary>
        public string Portal { get; set; } = string.Empty;
    }
}
