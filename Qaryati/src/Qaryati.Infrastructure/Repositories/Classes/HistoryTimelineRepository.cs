
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.HistoryTimeline;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public sealed class HistoryTimelineRepository(QaryatiDbContext db) : IHistoryTimelineRepository
{
    public async Task<TimelineSnapshot> LoadAsync(int villageId, CancellationToken ct)
    {
        var village = await db.Villages.AsNoTracking().Where(x => x.Id == villageId)
        .Select(x => new TimelineVillage(x.Id, x.Name)).SingleOrDefaultAsync(ct);

        if (village is null) return new TimelineSnapshot(null, []);

        var events = await db.HistoricalEvents.AsNoTracking().Where(x => x.VillageId == villageId)
        .Select(x => new TimelineEvent(x.Id, x.VillageId, x.Title, x.Description,
        x.EventDate, x.IsApproximateDate)).ToListAsync(ct);

        return new TimelineSnapshot(village, events);
    }
}
