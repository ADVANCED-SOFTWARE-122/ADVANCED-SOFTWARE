
using FluentValidation;
using Qaryati.Application.Economy.Interfaces;
using Qaryati.Application.Mappers;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Contracts.DTO.Requests.Economy;
using Qaryati.Contracts.DTO.Responses.Economy;

namespace Qaryati.Application.Economy.Classes;

public class EconomicActivityService : IEconomicActivityService
{
    private readonly IEconomicActivityRepository _repository;
    private readonly IVillageRepository _villageRepository;
    private readonly EconomicActivityMapper _mapper;

    private readonly IValidator<CreateEconomicActivityRequest> _createValidator;
    private readonly IValidator<UpdateEconomicActivityRequest> _updateValidator;

    public EconomicActivityService(
        IEconomicActivityRepository repository,
        IVillageRepository villageRepository,
        EconomicActivityMapper mapper,
        IValidator<CreateEconomicActivityRequest> createValidator,
        IValidator<UpdateEconomicActivityRequest> updateValidator)
    {
        _repository = repository;
        _villageRepository = villageRepository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<List<EconomicActivityResponse>> GetByVillageAsync(int villageId)
    {
        await EnsureVillageExistsAsync(villageId);

        var activities = await _repository.GetByVillageAsync(villageId);

        return activities.Select(_mapper.ToResponse).ToList();
    }

    public async Task<EconomicActivityResponse> GetByIdAsync(int villageId, int id)
    {
        var activity = await _repository.GetByIdAsync(villageId, id);

        if (activity is null)
            throw new EconomicActivityNotFoundException(villageId, id);

        return _mapper.ToResponse(activity);
    }

    public async Task<EconomicActivityResponse> CreateAsync(
        int villageId,
        CreateEconomicActivityRequest request)
    {
        await EnsureVillageExistsAsync(villageId);

        await _createValidator.ValidateAndThrowAsync(request);

        var activity = _mapper.ToEntity(villageId, request);

        await _repository.AddAsync(activity);
        await _repository.SaveChangesAsync();

        return await GetByIdAsync(villageId, activity.Id);
    }

    public async Task<EconomicActivityResponse> UpdateAsync(
        int villageId,
        int id,
        UpdateEconomicActivityRequest request)
    {
        var activity = await _repository.GetByIdAsync(villageId, id);

        if (activity is null)
            throw new EconomicActivityNotFoundException(villageId, id);

        await _updateValidator.ValidateAndThrowAsync(request);

        _mapper.UpdateEntity(activity, request);

        await _repository.SaveChangesAsync();

        return _mapper.ToResponse(activity);
    }

    public async Task DeleteAsync(int villageId, int id)
    {
        var activity = await _repository.GetByIdAsync(villageId, id);

        if (activity is null)
            throw new EconomicActivityNotFoundException(villageId, id);

        await _repository.DeleteAsync(activity);
        await _repository.SaveChangesAsync();
    }

    private async Task EnsureVillageExistsAsync(int villageId)
    {
        var village = await _villageRepository.GetByIdAsync(villageId);

        if (village is null)
            throw new VillageNotFoundException(villageId);
    }
}
