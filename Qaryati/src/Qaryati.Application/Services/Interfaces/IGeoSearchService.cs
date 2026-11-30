
using Qaryati.Contracts.DTO.Requests.Geography;
using Qaryati.Contracts.DTO.Responses.Geography;

namespace Qaryati.Application.Geography;

public interface IGeoSearchService
{
    Task<GeoSearchResultResponse> SearchAsync(GeoSearchVillagesRequest request, CancellationToken cancellationToken = default);
}
