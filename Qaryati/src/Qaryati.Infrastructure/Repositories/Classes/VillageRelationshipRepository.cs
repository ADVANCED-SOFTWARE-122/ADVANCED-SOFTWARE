
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public class VillageRelationshipRepository : IVillageRelationshipRepository
{
    private readonly QaryatiDbContext _context;

    public VillageRelationshipRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public Task<List<VillageRelationship>> GetAllAsync(int villageId)
    {
        return _context.VillageRelationships.AsNoTracking().Include(r => r.RelatedVillage).Where(r => r.VillageId == villageId).OrderBy(r => r.RelatedVillage.Name).ThenBy(r => r.Id).ToListAsync();
    }

    public Task<VillageRelationship?> GetByIdAsync(int villageId, int id)
    {
        return _context.VillageRelationships.Include(r => r.RelatedVillage).FirstOrDefaultAsync(r => r.VillageId == villageId && r.Id == id);
    }

    public Task<bool> ExistsAsync(int villageId, int relatedVillageId, VillageRelationshipType type, int? excludeId = null)
    {
        return _context.VillageRelationships.AnyAsync(r => r.VillageId == villageId && r.RelatedVillageId == relatedVillageId && r.Type == type && (!excludeId.HasValue || r.Id != excludeId.Value));
    }

    public async Task AddAsync(VillageRelationship relationship)
    {
        await _context.VillageRelationships.AddAsync(relationship);
    }

    public void Delete(VillageRelationship relationship)
    {
        _context.VillageRelationships.Remove(relationship);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
