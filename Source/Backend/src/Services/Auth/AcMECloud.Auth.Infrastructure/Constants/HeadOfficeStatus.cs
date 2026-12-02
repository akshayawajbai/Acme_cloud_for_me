namespace AcMECloud.Auth.Infrastructure.Constants
{
    /// <summary>
    /// The legacy admin_portal.head_office.STATUS values (column comment "1 - Created 2 - Activated 3 - De Activated").
    /// </summary>
    public enum HeadOfficeStatus
    {
        /// <summary>The head office is registered but not activated yet.</summary>
        Created = 1,

        /// <summary>The head office is activated: the only status that may sign in (ADR-020, an intentional improvement on the legacy).</summary>
        Activated = 2,

        /// <summary>The head office is deactivated.</summary>
        DeActivated = 3
    }
}
