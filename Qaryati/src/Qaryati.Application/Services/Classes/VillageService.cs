
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Villages;
using Qaryati.Contracts.DTO.Responses.Common;
using Qaryati.Contracts.DTO.Responses.Villages;
using Qaryati.Domain.Villages;
using Qaryati.Application.Mappers;
using Qaryati.Application.Villages.Interfaces;
namespace Qaryati.Application.Services.Classes;

public class VillageService : IVillageService
{
    private readonly IVillageRepository _villageRepository;

    public VillageService(IVillageRepository villageRepository)
    {
        _villageRepository = villageRepository;
    }

    public async Task<PagedResponse<VillageResponse>> GetAllAsync(VillageQueryRequest request)
    {
        var villages = await _villageRepository.GetAllAsync(request.Search, request.Governorate, request.Page, request.PageSize, request.SortBy, request.SortDirection);
        var totalCount = await _villageRepository.CountAsync(request.Search, request.Governorate);
        return new PagedResponse<VillageResponse>
        {
            Items = villages.Select(VillageMapper.ToResponse).ToList(),
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize)
        };
    }

    public async Task<VillageResponse?> GetByIdAsync(int id)
    {
        var village = await _villageRepository.GetByIdAsync(id);
        return village is null ? null : VillageMapper.ToResponse(village);
    }

    public async Task<VillageResponse> CreateAsync(CreateVillageRequest request)
    {
        if (await _villageRepository.SlugExistsAsync(request.Slug)) throw new InvalidOperationException($"A village with slug '{request.Slug}' already exists.");
        var now = DateTime.UtcNow;
        var village = new Village
        {
            Name = request.Name,
            Slug = request.Slug,
            Governorate = request.Governorate,
            Description = request.Description,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await _villageRepository.AddAsync(village);
        await _villageRepository.SaveChangesAsync();
        return VillageMapper.ToResponse(village);
    }

    public async Task<VillageResponse?> UpdateAsync(int id, UpdateVillageRequest request)
    {
        var village = await _villageRepository.GetByIdForUpdateAsync(id);
        if (village is null) return null;
        if (village.Slug != request.Slug && await _villageRepository.SlugExistsAsync(request.Slug)) throw new InvalidOperationException($"A village with slug '{request.Slug}' already exists.");
        village.Name = request.Name;
        village.Slug = request.Slug;
        village.Governorate = request.Governorate;
        village.Description = request.Description;
        village.UpdatedAtUtc = DateTime.UtcNow;
        await _villageRepository.SaveChangesAsync();
        return VillageMapper.ToResponse(village);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var deleted = await _villageRepository.DeleteAsync(id);
        if (!deleted) return false;
        await _villageRepository.SaveChangesAsync();
        return true;
    }

}
