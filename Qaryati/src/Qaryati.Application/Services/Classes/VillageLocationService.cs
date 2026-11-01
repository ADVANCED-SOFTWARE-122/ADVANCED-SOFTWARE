using Qaryati.Application.Mappers;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Geography;
using Qaryati.Contracts.DTO.Responses.Geography;

namespace Qaryati.Application.Services.Classes;

public class VillageLocationService(IVillageLocationRepository repository) : IVillageLocationService
{
    public async Task<List<VillageLocationResponse>?> GetAllAsync(int villageId)
    {
        if (!await repository.VillageExistsAsync(villageId)) return null;
        var locations = await repository.GetAllAsync(villageId);
        return locations.Select(VillageLocationMapper.ToResponse).ToList();

    }

    public async Task<VillageLocationResponse?> GetByIdAsync(int villageId, int id)
    {
        var location = await repository.GetByIdAsync(villageId, id);
        return location is null ? null : VillageLocationMapper.ToResponse(location);
    }

    public async Task<VillageLocationResponse?> CreateAsync(int villageId, CreateVillageLocationRequest request)
    {
        if (!await repository.VillageExistsAsync(villageId)) return null;
        var location = VillageLocationMapper.ToEntity(request, villageId);
        await repository.AddAsync(location);
        await repository.SaveChangesAsync();
        return VillageLocationMapper.ToResponse(location);
    }

    public async Task<VillageLocationResponse?> UpdateAsync(int villageId, int id, UpdateVillageLocationRequest request)
    {
        var location = await repository.GetByIdAsync(villageId, id);
        if (location is null) return null;
        VillageLocationMapper.UpdateEntity(location, request);
        await repository.SaveChangesAsync();
        return VillageLocationMapper.ToResponse(location);
    }

    public async Task<bool> DeleteAsync(int villageId, int id)
    {
        var location = await repository.GetByIdAsync(villageId, id);
        if (location is null) return false;
        await repository.DeleteAsync(location);
        await repository.SaveChangesAsync();
        return true;
    }
}
