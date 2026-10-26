
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Villages;
using Qaryati.Contracts.DTO.Responses.Villages;
using Qaryati.Domain.Villages;

namespace Qaryati.Application.Services.Classes;

public class VillageService : IVillageService
{
    private readonly IVillageRepository _villageRepository;

    public VillageService(IVillageRepository villageRepository)
    {
        _villageRepository = villageRepository;
    }

    public async Task<List<VillageResponse>> GetAllAsync()
    {
        var villages = await _villageRepository.GetAllAsync();

        return villages.Select(MapToResponse).ToList();
    }

    public async Task<VillageResponse?> GetByIdAsync(int id)
    {
        var village = await _villageRepository.GetByIdAsync(id);

        return village == null ? null : MapToResponse(village);
    }

    public async Task<VillageResponse> CreateAsync(CreateVillageRequest request)
    {
        if (await _villageRepository.SlugExistsAsync(request.Slug))
        {
            throw new InvalidOperationException(
                $"A village with slug '{request.Slug}' already exists.");
        }

        var village = new Village
        {
            Name = request.Name,
            Slug = request.Slug,
            Governorate = request.Governorate,
            Description = request.Description,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await _villageRepository.AddAsync(village);
        await _villageRepository.SaveChangesAsync();

        return MapToResponse(village);
    }

    private static VillageResponse MapToResponse(Village village)
    {
        return new VillageResponse
        {
            Id = village.Id,
            Name = village.Name,
            Slug = village.Slug,
            Governorate = village.Governorate,
            Description = village.Description,
            CreatedAtUtc = village.CreatedAtUtc,
            UpdatedAtUtc = village.UpdatedAtUtc
        };
    }
}
