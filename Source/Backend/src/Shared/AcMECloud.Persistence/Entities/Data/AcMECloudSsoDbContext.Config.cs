namespace AcMECloud.Persistence.Entities.Data
{
    /// <summary>
    /// Hand-written part of the user and sign-in database context (admin_portal, used by the Auth service only); tools/scaffold-db.ps1
    /// never touches this file, so it survives every re-scaffold of AcMECloudSsoDbContext.cs.
    /// </summary>
    public partial class AcMECloudSsoDbContext
    {
        /// <summary>
        /// Called by the generated OnModelCreating after the scaffolded mappings; adds the model settings that must survive a re-scaffold.
        /// </summary>
        /// <param name="modelBuilder">The model builder of the context.</param>
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            ArgumentNullException.ThrowIfNull(modelBuilder);

            // Hand-written model settings go here (query filters, indexes and anything else that must survive a re-scaffold),
            // for example: modelBuilder.Entity<AppUser>().HasQueryFilter(row => !row.IsDeleted);
        }
    }
}
