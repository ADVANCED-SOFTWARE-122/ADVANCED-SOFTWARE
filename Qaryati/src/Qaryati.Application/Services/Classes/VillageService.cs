
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Villages;
using Qaryati.Application.Repositories.Interfaces;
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

        return villages.Select(village => new VillageResponse
        {
            Id = village.Id,
            Name = village.Name,
            Slug = village.Slug,
            Governorate = village.Governorate,
            Description = village.Description,
            CreatedAtUtc = village.CreatedAtUtc,
            UpdatedAtUtc = village.UpdatedAtUtc
        }).ToList();
    }

    public async Task<VillageResponse?> GetByIdAsync(int id)
    {
        var village = await _villageRepository.GetByIdAsync(id);

        if (village == null)
            return null;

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