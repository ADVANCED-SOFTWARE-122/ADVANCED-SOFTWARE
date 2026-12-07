
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Economy.Interfaces;
using Qaryati.Domain.Economy;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories;

public class EconomicActivityRepository : IEconomicActivityRepository
{
    private readonly QaryatiDbContext _context;

    public EconomicActivityRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task<List<EconomicActivity>> GetByVillageAsync(int villageId)
    {
        return await _context.EconomicActivities
            .AsNoTracking()
            .Where(activity => activity.VillageId == villageId)
            .OrderBy(activity => activity.Name)
            .ThenBy(activity => activity.Id)
            .ToListAsync();
    }

    public async Task<EconomicActivity?> GetByIdAsync(int villageId, int id)
    {
        return await _context.EconomicActivities
            .FirstOrDefaultAsync(activity =>
                activity.VillageId == villageId &&
                activity.Id == id);
    }

    public async Task AddAsync(EconomicActivity activity)
    {
        await _context.EconomicActivities.AddAsync(activity);
    }

    public Task DeleteAsync(EconomicActivity activity)
    {
        _context.EconomicActivities.Remove(activity);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
