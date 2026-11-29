
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Contracts.Enums.Villages;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Persistence;
using Qaryati.Infrastructure.Sorting.Village.Classes;

namespace Qaryati.Infrastructure.Repositories;

public class VillageRepository : IVillageRepository
{
    private readonly QaryatiDbContext _context;
    private readonly VillageSortStrategyResolver _sortResolver;

    public VillageRepository(QaryatiDbContext context, VillageSortStrategyResolver sortResolver)
    {
        _context = context;
        _sortResolver = sortResolver;
    }

    public async Task<List<Village>> GetAllAsync(string? search, string? governorate, int page, int pageSize, VillageSortBy sortBy, SortDirection sortDirection)
    {
        IQueryable<Village> query = _context.Villages.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(v => v.Name.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(governorate))
        {
            query = query.Where(v => v.Governorate == governorate);
        }
        var strategy = _sortResolver.Resolve(sortBy);
        query = strategy.Apply(query, sortDirection);
        return await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
    }
    public async Task<int> CountAsync(string? search, string? governorate)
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
        return await _context.Database
            .SqlQuery<bool>($"""
            SELECT EXISTS (
                SELECT 1
                FROM "Villages"
                WHERE "Slug" = {slug}
            ) AS "Value"
            """)
            .SingleAsync();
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
        if (village is null) return false;
        _context.Villages.Remove(village);
        return true;
    }
}
