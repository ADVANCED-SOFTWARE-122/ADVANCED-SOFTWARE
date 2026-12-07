
using FluentValidation;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Heritage.Interfaces;
using Qaryati.Application.Heritage.Mappers;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Contracts.DTO.Requests.Heritage;
using Qaryati.Contracts.DTO.Responses.Heritage;

namespace Qaryati.Application.Heritage.Classes;

public class HeritageSiteService : IHeritageSiteService
{
    private readonly IHeritageSiteRepository _repository;
    private readonly IVillageRepository _villageRepository;
    private readonly HeritageSiteMapper _mapper;

    private readonly IValidator<CreateHeritageSiteRequest> _createValidator;

    private readonly IValidator<UpdateHeritageSiteRequest> _updateValidator;

    public HeritageSiteService(
        IHeritageSiteRepository repository,
        IVillageRepository villageRepository,
        HeritageSiteMapper mapper,
        IValidator<CreateHeritageSiteRequest> createValidator,
        IValidator<UpdateHeritageSiteRequest> updateValidator)
    {
        _repository = repository;
        _villageRepository = villageRepository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<List<HeritageSiteResponse>> GetByVillageAsync(int villageId)
    {
        await EnsureVillageExistsAsync(villageId);
        var sites = await _repository.GetByVillageAsync(villageId);
        return sites.Select(_mapper.ToResponse).ToList();
    }

    public async Task<HeritageSiteResponse> GetByIdAsync(int villageId, int id)
    {
        var site = await _repository.GetByIdAsync(villageId, id);
        if (site is null) throw new HeritageSiteNotFoundException(villageId, id);
        return _mapper.ToResponse(site);
    }

    public async Task<HeritageSiteResponse> CreateAsync(int villageId, CreateHeritageSiteRequest request)
    {
        await EnsureVillageExistsAsync(villageId);
        await _createValidator.ValidateAndThrowAsync(request);
        var site = _mapper.ToEntity(villageId, request);
        await _repository.AddAsync(site);
        await _repository.SaveChangesAsync();
        return await GetByIdAsync(villageId, site.Id);
    }

    public async Task<HeritageSiteResponse> UpdateAsync(int villageId, int id, UpdateHeritageSiteRequest request)
    {
        var site = await _repository.GetByIdAsync(villageId, id);
        if (site is null) throw new HeritageSiteNotFoundException(villageId, id);
        await _updateValidator.ValidateAndThrowAsync(request);
        _mapper.UpdateEntity(site, request);
        await _repository.SaveChangesAsync();
        return _mapper.ToResponse(site);
    }

    public async Task DeleteAsync(int villageId, int id)
    {
        var site = await _repository.GetByIdAsync(villageId, id);
        if (site is null) throw new HeritageSiteNotFoundException(villageId, id);
        await _repository.DeleteAsync(site);
        await _repository.SaveChangesAsync();
    }

    private async Task EnsureVillageExistsAsync(int villageId)
    {
        var village = await _villageRepository.GetByIdAsync(villageId);
        if (village is null) throw new VillageNotFoundException(villageId);
    }
}
