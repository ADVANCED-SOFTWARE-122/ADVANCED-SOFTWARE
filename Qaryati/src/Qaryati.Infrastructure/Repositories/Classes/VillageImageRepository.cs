using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories;

public class VillageImageRepository(QaryatiDbContext context) : IVillageImageRepository
{
    public async Task<List<VillageImage>> GetAllAsync(int villageId)
    {
        return await context.VillageImages.Where(x => x.VillageId == villageId).OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<VillageImage?> GetByIdAsync(int id)
    {
        return await context.VillageImages.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(VillageImage image)
    {
        await context.VillageImages.AddAsync(image);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var image = await context.VillageImages.FindAsync(id);
        if (image is null) return false;
        context.VillageImages.Remove(image);
        return true;
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
    public async Task<bool> VillageExistsAsync(int villageId)
    {
        return await context.Villages.AnyAsync(x => x.Id == villageId);
    }
}
