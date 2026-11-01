
using Qaryati.Application.Services.Interfaces;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Application.Villages.Mappers;
using Qaryati.Contracts.DTO.Requests.VillageNames;
using Qaryati.Contracts.DTO.Responses.VillageNames;

namespace Qaryati.Application.Services.Classes;

public class VillageNameService(
    IVillageNameRepository repository) : IVillageNameService
{
    public async Task<List<VillageNameResponse>> GetAllAsync(int villageId)
    {
        var names = await repository.GetAllAsync(villageId);
        return names.Select(VillageNameMapper.ToResponse).ToList();
    }

    public async Task<VillageNameResponse?> GetByIdAsync(int id)
    {
        var name = await repository.GetByIdAsync(id);
        return name is null ? null : VillageNameMapper.ToResponse(name);
    }
    public async Task<VillageNameResponse> CreateAsync(
        int villageId,
        CreateVillageNameRequest request)
    {
        var entity = VillageNameMapper.ToEntity(request);
        entity.VillageId = villageId;

        await repository.AddAsync(entity);
        await repository.SaveChangesAsync();

        return VillageNameMapper.ToResponse(entity);
    }

    public async Task<VillageNameResponse?> UpdateAsync(
        int id,
        UpdateVillageNameRequest request)
    {
        var entity = await repository.GetByIdAsync(id);

        if (entity is null)
            return null;

        VillageNameMapper.UpdateEntity(entity, request);
        await repository.SaveChangesAsync();

        return VillageNameMapper.ToResponse(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var deleted = await repository.DeleteAsync(id);

        if (!deleted)
            return false;

        await repository.SaveChangesAsync();
        return true;
    }
}
