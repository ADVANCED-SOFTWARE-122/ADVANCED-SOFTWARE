using Microsoft.EntityFrameworkCore;
using Qaryati.Application.HeritagePreservation;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public class HeritagePriorityRepository : IHeritagePriorityRepository
{
    private readonly QaryatiDbContext _context;

    public HeritagePriorityRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task<List<HeritagePriorityCandidate>> GetCandidatesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.HeritageSites.AsNoTracking().Select(site => new HeritagePriorityCandidate
        {
            SiteId = site.Id,
            VillageId = site.VillageId,
            SiteName = site.Name,
            VillageName = site.Village.Name,
            Governorate = site.Village.Governorate,
            Description = site.Description,
            Latitude = site.Latitude,
            Longitude = site.Longitude,
            VillageHistoricalSourceCount = site.Village.HistoricalEvents.Where(e => e.SourceId.HasValue && e.Source != null).Select(e => e.SourceId).Distinct().Count(),
            VillageImageCount = site.Village.Images.Count
        }).ToListAsync(cancellationToken);
    }
}
