#nullable enable
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AcMECloud.Persistence.Entities.Data;

public partial class AcMECloudSsoDbContext : DbContext
{
    public AcMECloudSsoDbContext(DbContextOptions<AcMECloudSsoDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
