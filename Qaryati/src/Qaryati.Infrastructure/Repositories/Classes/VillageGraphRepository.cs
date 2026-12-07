
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.VillageGraph;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public sealed class VillageGraphRepository(QaryatiDbContext context) : IVillageGraphRepository
{
    public async Task<VillageGraphSnapshot> GetSnapshotAsync(CancellationToken ct = default)
    {
        var villages = await context.Villages.AsNoTracking().Select(x => new GraphVillage(x.Id, x.Name)).ToListAsync(ct);
        var relationships = await context.VillageRelationships.AsNoTracking().Select(x => new GraphRelationship(x.VillageId, x.RelatedVillageId, (int)x.Type)).ToListAsync(ct);
        return new VillageGraphSnapshot(villages, relationships);
    }
}
