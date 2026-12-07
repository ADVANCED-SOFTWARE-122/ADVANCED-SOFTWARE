using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Qaryati.Domain.Auditing;
using Qaryati.Domain.Economy;
using Qaryati.Domain.Facilities;
using Qaryati.Domain.Geography;
using Qaryati.Domain.Heritage;
using Qaryati.Domain.History;
using Qaryati.Domain.Population;
using Qaryati.Domain.Sources;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Identity;
using Qaryati.Domain.Jobs;

namespace Qaryati.Infrastructure.Persistence;

public class QaryatiDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public QaryatiDbContext(
        DbContextOptions<QaryatiDbContext> options) : base(options)
    {
    }

    public DbSet<Village> Villages => Set<Village>();
    public DbSet<VillageName> VillageNames => Set<VillageName>();
    public DbSet<VillageRelationship> VillageRelationships => Set<VillageRelationship>();
    public DbSet<VillageLocation> VillageLocations => Set<VillageLocation>();
    public DbSet<PopulationRecord> PopulationRecords => Set<PopulationRecord>();
    public DbSet<HistoricalEvent> HistoricalEvents => Set<HistoricalEvent>();
    public DbSet<HeritageSite> HeritageSites => Set<HeritageSite>();
    public DbSet<CulturalCharacteristic> CulturalCharacteristics => Set<CulturalCharacteristic>();
    public DbSet<EconomicActivity> EconomicActivities => Set<EconomicActivity>();
    public DbSet<PublicFacility> PublicFacilities => Set<PublicFacility>();
    public DbSet<InformationSource> InformationSources => Set<InformationSource>();
    public DbSet<AuditRecord> AuditRecords => Set<AuditRecord>();
    public DbSet<VillageImage> VillageImages => Set<VillageImage>();
    public DbSet<BackgroundJob> BackgroundJobs => Set<BackgroundJob>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BackgroundJob>().HasIndex(x => new { x.OwnerId, x.IdempotencyKey }).IsUnique();
        modelBuilder.Entity<BackgroundJob>().HasIndex(x => new { x.Status, x.NextAttemptAtUtc });
        modelBuilder.Entity<BackgroundJob>().HasIndex(x => new { x.Status, x.LeaseExpiresAtUtc });

        modelBuilder.Entity<BackgroundJob>().ToTable("BackgroundJobs", table =>
        {
            table.HasCheckConstraint("CK_BackgroundJobs_Progress", "\"Progress\" BETWEEN 0 AND 100");
            table.HasCheckConstraint("CK_BackgroundJobs_Attempts", "\"AttemptCount\" >= 0 AND \"MaxAttempts\" > 0 AND \"AttemptCount\" <= \"MaxAttempts\"");
        });
    }
}
