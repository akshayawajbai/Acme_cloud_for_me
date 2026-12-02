namespace AcMECloud.Auth.Infrastructure.Models.Output.Authentication
{
    /// <summary>
    /// One row of the existing Rights.FetchUserRightsForMenu query on a head-office database: a legacy activity and whether the role holds it.
    /// </summary>
    public class LegacyRightResult: SessionRightResult
    {
        /// <summary>Gets or sets rights_activities.TYPE (0 page level, 1 task level).</summary>
        public int Type { get; set; }

        /// <summary>Gets or sets USER_RIGHTS: "true" when rights_user allows the activity to the role, else "false" (the legacy text).</summary>
        public string UserRights { get; set; } = string.Empty;
    }
}
