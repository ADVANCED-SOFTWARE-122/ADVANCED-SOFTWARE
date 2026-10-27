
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

    public async Task<List<Village>> GetAllAsync(string? search,string? governorate,int page,int pageSize)
    {
        var query = _context.Villages.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(v => v.Name.Contains(search));
        }
        if (!string.IsNullOrWhiteSpace(governorate))
        {
            query = query.Where(v => v.Governorate == governorate);
        }
        return await query.OrderBy(v => v.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
    }

    public async Task<int> CountAsync(string? search,string? governorate)
    {
        var query = _context.Villages.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(v => v.Name.Contains(search));
        }
        if (!string.IsNullOrWhiteSpace(governorate))
        {
            query = query.Where(v => v.Governorate == governorate);
        }
        return await query.CountAsync();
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
    public async Task<Village?> GetByIdForUpdateAsync(int id)
{
    return await _context.Villages.FirstOrDefaultAsync(v => v.Id == id);
}
   
   public async Task<bool> DeleteAsync(int id)
{
    var village = await _context.Villages.FirstOrDefaultAsync(v => v.Id == id);
    if (village is null)return false;
    _context.Villages.Remove(village);
    return true;
}


}
