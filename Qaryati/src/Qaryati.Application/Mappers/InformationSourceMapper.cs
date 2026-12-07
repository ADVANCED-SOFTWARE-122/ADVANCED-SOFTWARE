using Qaryati.Contracts.DTO.Requests.Sources;
using Qaryati.Contracts.DTO.Responses.Sources;
using Qaryati.Domain.Sources;

namespace Qaryati.Application.Sources.Mappers;

public class InformationSourceMapper
{
    public InformationSourceResponse ToResponse(InformationSource source)
    {
        return new InformationSourceResponse
        {
            Id = source.Id,
            Title = source.Title,
            Publisher = source.Publisher,
            Url = source.Url,
            PublishedAtUtc = source.PublishedAtUtc,
            AccessedAtUtc = source.AccessedAtUtc,
            Notes = source.Notes
        };
    }

    public InformationSource ToEntity(CreateInformationSourceRequest request)
    {
        return new InformationSource
        {
            Title = request.Title,
            Publisher = request.Publisher,
            Url = request.Url,
            PublishedAtUtc = request.PublishedAtUtc,
            AccessedAtUtc = DateTime.UtcNow,
            Notes = request.Notes
        };
    }

    public void UpdateEntity(InformationSource source, UpdateInformationSourceRequest request)
    {
        source.Title = request.Title;
        source.Publisher = request.Publisher;
        source.Url = request.Url;
        source.PublishedAtUtc = request.PublishedAtUtc;
        source.Notes = request.Notes;
        source.AccessedAtUtc = DateTime.UtcNow;
    }
}
