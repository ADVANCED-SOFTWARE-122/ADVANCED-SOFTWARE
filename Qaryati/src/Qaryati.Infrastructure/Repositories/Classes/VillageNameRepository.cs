
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Persistence;
namespace Qaryati.Infrastructure.Repositories;

public class VillageNameRepository(QaryatiDbContext context) : IVillageNameRepository
{
    public async Task<List<VillageName>> GetAllAsync(int villageId)
    {
        return await context.VillageNames.Where(x => x.VillageId == villageId).OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<VillageName?> GetByIdAsync(int id)
    {
        return await context.VillageNames.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(VillageName villageName)
    {
        await context.VillageNames.AddAsync(villageName);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var villageName = await context.VillageNames.FindAsync(id);
        if (villageName is null) return false;
        context.VillageNames.Remove(villageName);
        return true;
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}
