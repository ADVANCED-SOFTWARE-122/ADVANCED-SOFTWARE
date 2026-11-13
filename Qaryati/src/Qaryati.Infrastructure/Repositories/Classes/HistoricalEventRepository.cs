
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Domain.History;
using Qaryati.Infrastructure.Persistence;


namespace Qaryati.Infrastructure.Repositories.Classes;

public class HistoricalEventRepository : IHistoricalEventRepository
{
    private readonly QaryatiDbContext _context;

    public HistoricalEventRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task<HistoricalEvent?> GetByIdAsync(int id)
    {
        return await _context.HistoricalEvents.Include(e => e.Source).FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<List<HistoricalEvent>> GetByVillageIdAsync(int villageId)
    {
        return await _context.HistoricalEvents.AsNoTracking().Include(e => e.Source).Where(e => e.VillageId == villageId).OrderBy(e => e.EventDate).ThenBy(e => e.Id).ToListAsync();
    }
    public async Task AddAsync(HistoricalEvent historicalEvent)
    {
        await _context.HistoricalEvents.AddAsync(historicalEvent);
    }
    public void Remove(HistoricalEvent historicalEvent)
    {
        _context.HistoricalEvents.Remove(historicalEvent);
    }
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
