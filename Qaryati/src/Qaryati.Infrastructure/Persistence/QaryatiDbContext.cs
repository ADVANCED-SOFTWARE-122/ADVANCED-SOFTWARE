
using Microsoft.EntityFrameworkCore;
using Qaryati.Domain.Villages;

namespace Qaryati.Infrastructure.Persistence;

public class QaryatiDbContext : DbContext
{
    public QaryatiDbContext(
    DbContextOptions<QaryatiDbContext> options) : base(options)
    {
    }

    public DbSet<Village> Villages => Set<Village>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(QaryatiDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
