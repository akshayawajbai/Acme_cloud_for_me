namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// The outcome of resolving a head office (ADR-020).
    /// </summary>
    public enum HeadOfficeSourceState
    {
        /// <summary>The head office is registered and activated, and its database can be reached with the server settings.</summary>
        Ready = 0,

        /// <summary>No head office has this code in admin_portal.head_office.</summary>
        NotFound = 1,

        /// <summary>The head office is registered but not activated (STATUS other than 2): refused, an intentional improvement on the legacy.</summary>
        NotActivated = 2,

        /// <summary>The head office has no usable DB_NAME or the HeadOfficeDatabase settings are not configured: not available, no fallback.</summary>
        NotAvailable = 3
    }
}
