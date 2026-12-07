
using FluentValidation;
using Qaryati.Application.Exceptions;
using Qaryati.Application.History.Interfaces;
using Qaryati.Application.History.Mappers;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Contracts.DTO.Requests.History;
using Qaryati.Contracts.DTO.Responses.History;

namespace Qaryati.Application.History.Classes;

public class HistoricalEventService : IHistoricalEventService
{
    private readonly IHistoricalEventRepository _repository;
    private readonly IVillageRepository _villageRepository;
    private readonly HistoricalEventMapper _mapper;

    private readonly IValidator<CreateHistoricalEventRequest> _createValidator;
    private readonly IValidator<UpdateHistoricalEventRequest> _updateValidator;

    public HistoricalEventService(IHistoricalEventRepository repository, IVillageRepository villageRepository, HistoricalEventMapper mapper, IValidator<CreateHistoricalEventRequest> createValidator, IValidator<UpdateHistoricalEventRequest> updateValidator)
    {
        _repository = repository;
        _villageRepository = villageRepository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<List<HistoricalEventResponse>> GetByVillageAsync(int villageId)
    {
        await EnsureVillageExistsAsync(villageId);
        var records = await _repository.GetByVillageIdAsync(villageId);
        return records.Select(_mapper.ToResponse).ToList();
    }

    public async Task<HistoricalEventResponse?> GetByIdAsync(int villageId, int id)
    {
        var record = await _repository.GetByIdAsync(id);
        if (record is null || record.VillageId != villageId)
            throw new HistoricalEventNotFoundException(villageId, id);
        return _mapper.ToResponse(record);
    }

    public async Task<HistoricalEventResponse?> CreateAsync(int villageId, CreateHistoricalEventRequest request)
    {
        await _createValidator.ValidateAndThrowAsync(request);
        await EnsureVillageExistsAsync(villageId);
        var record = _mapper.ToEntity(villageId, request);
        await _repository.AddAsync(record);
        await _repository.SaveChangesAsync();
        return await GetByIdAsync(villageId, record.Id);
    }

    public async Task<HistoricalEventResponse?> UpdateAsync(int villageId, int id, UpdateHistoricalEventRequest request)
    {
        var record = await _repository.GetByIdAsync(id);
        if (record is null || record.VillageId != villageId) throw new HistoricalEventNotFoundException(villageId, id);
        await _updateValidator.ValidateAndThrowAsync(request);
        _mapper.UpdateEntity(record, request);
        await _repository.SaveChangesAsync();
        return await GetByIdAsync(villageId, id);
    }

    public async Task<bool> DeleteAsync(int villageId, int id)
    {
        var record = await _repository.GetByIdAsync(id);
        if (record is null || record.VillageId != villageId) throw new HistoricalEventNotFoundException(villageId, id);
        _repository.Remove(record);
        await _repository.SaveChangesAsync();
        return true;
    }

    private async Task EnsureVillageExistsAsync(int villageId)
    {
        var village = await _villageRepository.GetByIdAsync(villageId);
        if (village is null) throw new VillageNotFoundException(villageId);
    }
}
