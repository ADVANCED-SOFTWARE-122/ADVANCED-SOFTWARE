
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Heritage.Interfaces;
using Qaryati.Domain.Heritage;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories;

public class HeritageSiteRepository : IHeritageSiteRepository
{
    private readonly QaryatiDbContext _context;
    public HeritageSiteRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task<List<HeritageSite>> GetByVillageAsync(int villageId)
    {
        return await _context.HeritageSites.AsNoTracking().Where(site => site.VillageId == villageId).OrderBy(site => site.Name).ThenBy(site => site.Id).ToListAsync();
    }

    public async Task<HeritageSite?> GetByIdAsync(int villageId, int id)
    {
        return await _context.HeritageSites.FirstOrDefaultAsync(site => site.VillageId == villageId && site.Id == id);
    }

    public async Task AddAsync(HeritageSite site)
    {
        await _context.HeritageSites.AddAsync(site);
    }

    public Task DeleteAsync(HeritageSite site)
    {
        _context.HeritageSites.Remove(site);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
