#nullable enable
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AcMECloud.Persistence.Entities.Data;

public partial class AcMECloudSdbDbContext : DbContext
{
    public AcMECloudSdbDbContext(DbContextOptions<AcMECloudSdbDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
