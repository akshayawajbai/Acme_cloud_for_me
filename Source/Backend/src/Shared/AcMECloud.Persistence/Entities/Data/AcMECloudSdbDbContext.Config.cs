namespace AcMECloud.Persistence.Entities.Data
{
    /// <summary>
    /// Hand-written part of the main database context (AcmeCloud_SDB, used by every service except Auth); tools/scaffold-db.ps1 never
    /// touches this file, so it survives every re-scaffold of AcMECloudSdbDbContext.cs.
    /// </summary>
    public partial class AcMECloudSdbDbContext
    {
        /// <summary>
        /// Called by the generated OnModelCreating after the scaffolded mappings; adds the model settings that must survive a re-scaffold.
        /// </summary>
        /// <param name="modelBuilder">The model builder of the context.</param>
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            ArgumentNullException.ThrowIfNull(modelBuilder);

            // Hand-written model settings go here (query filters, indexes and anything else that must survive a re-scaffold),
            // for example: modelBuilder.Entity<MastersCurrency>().HasQueryFilter(row => !row.IsDeleted);
        }
    }
}
