
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Facilities.Interfaces;
using Qaryati.Domain.Facilities;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories;

public class PublicFacilityRepository : IPublicFacilityRepository
{
    private readonly QaryatiDbContext _context;

    public PublicFacilityRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task<List<PublicFacility>> GetByVillageAsync(int villageId)
    {
        return await _context.PublicFacilities
            .AsNoTracking()
            .Where(facility => facility.VillageId == villageId)
            .OrderBy(facility => facility.Name)
            .ThenBy(facility => facility.Id)
            .ToListAsync();
    }

    public async Task<PublicFacility?> GetByIdAsync(int villageId, int id)
    {
        return await _context.PublicFacilities
            .FirstOrDefaultAsync(facility =>
                facility.VillageId == villageId &&
                facility.Id == id);
    }

    public async Task AddAsync(PublicFacility facility)
    {
        await _context.PublicFacilities.AddAsync(facility);
    }

    public Task DeleteAsync(PublicFacility facility)
    {
        _context.PublicFacilities.Remove(facility);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
