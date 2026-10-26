using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Persistence;
namespace Qaryati.Infrastructure.Repositories.Classes;
public class VillageRepository : IVillageRepository
{
    private readonly QaryatiDbContext _context;

    public VillageRepository(QaryatiDbContext context)
    {
    _context = context;
    }

    public async Task<List<Village>> GetAllAsync()
    {
    return await _context.Villages.AsNoTracking().OrderBy(v => v.Name).ToListAsync();
    }

    public async Task<Village?> GetByIdAsync(int id)
    {
    return await _context.Villages.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<bool> SlugExistsAsync(string slug)
    {
    return await _context.Villages.AnyAsync(v => v.Slug == slug);
    }

    public async Task AddAsync(Village village)
    {
    await _context.Villages.AddAsync(village);
    }

    public async Task SaveChangesAsync()
    {
    await _context.SaveChangesAsync();
    }
}