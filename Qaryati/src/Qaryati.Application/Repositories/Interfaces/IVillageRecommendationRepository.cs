
namespace Qaryati.Application.Recommendations;

public interface IVillageRecommendationRepository
{
    Task<List<VillageRecommendationSnapshot>> GetSnapshotsAsync(CancellationToken cancellationToken = default);
}
