
namespace Qaryati.Application.VillageGraph;

public interface IVillageGraphRepository
{
    Task<VillageGraphSnapshot> GetSnapshotAsync(CancellationToken ct = default);
}
