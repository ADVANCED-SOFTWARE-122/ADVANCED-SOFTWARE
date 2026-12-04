using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Qaryati.Infrastructure.Persistence;

public class QaryatiDbContextFactory : IDesignTimeDbContextFactory<QaryatiDbContext>
{
    public QaryatiDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<QaryatiDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Database=QaryatiDesignTime;Username=design_time;Password=design_time");
        return new QaryatiDbContext(optionsBuilder.Options);
    }
}
