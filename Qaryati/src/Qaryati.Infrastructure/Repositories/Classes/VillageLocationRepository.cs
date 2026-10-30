
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Domain.Geography;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public class VillageLocationRepository(
    QaryatiDbContext context) : IVillageLocationRepository
{
    public Task<bool> VillageExistsAsync(int villageId)
    {
        return context.Villages.AnyAsync(v => v.Id == villageId);
    }

    public Task<List<VillageLocation>> GetAllAsync(int villageId)
    {
        return context.VillageLocations.AsNoTracking().Where(x => x.VillageId == villageId).OrderBy(x => x.Id).ToListAsync();
    }

    public Task<VillageLocation?> GetByIdAsync(int villageId, int id)
    {
        return context.VillageLocations.FirstOrDefaultAsync(x => x.VillageId == villageId && x.Id == id);
    }

    public async Task AddAsync(VillageLocation location)
    {
        await context.VillageLocations.AddAsync(location);
    }

    public Task DeleteAsync(VillageLocation location)
    {
        context.VillageLocations.Remove(location);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}
