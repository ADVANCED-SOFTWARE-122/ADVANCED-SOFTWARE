
using Qaryati.Contracts.DTO.Requests.Recommendations;
using Qaryati.Contracts.DTO.Responses.Recommendations;

namespace Qaryati.Application.Recommendations;

public interface IVillageRecommendationService
{
    Task<List<VillageRecommendationResponse>> RecommendAsync(int villageId, VillageRecommendationRequest request, CancellationToken cancellationToken = default);
}
