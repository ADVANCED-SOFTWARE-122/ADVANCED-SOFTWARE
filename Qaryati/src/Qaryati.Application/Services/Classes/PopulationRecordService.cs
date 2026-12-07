using Qaryati.Application.Population.Interfaces;
using Qaryati.Application.Population.Mappers;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Contracts.DTO.Requests.Population;
using Qaryati.Contracts.DTO.Responses.Population;
namespace Qaryati.Application.Population.Classes;

public class PopulationRecordService : IPopulationRecordService
{
    private readonly IPopulationRecordRepository _repository;
    private readonly IVillageRepository _villageRepository;
    private readonly PopulationRecordMapper _mapper;

    public PopulationRecordService(IPopulationRecordRepository repository, IVillageRepository villageRepository, PopulationRecordMapper mapper)
    {
        _repository = repository;
        _villageRepository = villageRepository;
        _mapper = mapper;
    }

    public async Task<List<PopulationRecordResponse>> GetByVillageAsync(int villageId)
    {
        var village = await _villageRepository.GetByIdAsync(villageId);
        if (village is null) { return []; }
        var records = await _repository.GetByVillageAsync(villageId);
        return records.Select(_mapper.ToResponse).ToList();
    }

    public async Task<PopulationRecordResponse?> GetByIdAsync(int villageId, int id)
    {
        var record = await _repository.GetByIdAsync(villageId, id);

        return record is null ? null : _mapper.ToResponse(record);
    }

    public async Task<PopulationRecordResponse?> CreateAsync(int villageId, CreatePopulationRecordRequest request)
    {
        var village = await _villageRepository.GetByIdAsync(villageId);

        if (village is null)
        {
            return null;
        }

        if (await _repository.ExistsForVillageAndYearAsync(villageId, request.ReferenceYear))
        {
            throw new InvalidOperationException("A population record already exists for this village and year.");
        }

        if (request.SourceId.HasValue && !await _repository.SourceExistsAsync(request.SourceId.Value))
        {
            throw new ArgumentException("The specified source does not exist.");
        }

        var record = _mapper.ToEntity(villageId, request);
        await _repository.AddAsync(record);
        await _repository.SaveChangesAsync();
        return await GetByIdAsync(villageId, record.Id);
    }

    public async Task<PopulationRecordResponse?> UpdateAsync(int villageId, int id, UpdatePopulationRecordRequest request)
    {
        var record = await _repository.GetByIdAsync(villageId, id);

        if (record is null)
        {
            return null;
        }

        if (await _repository.ExistsForVillageAndYearAsync(
                villageId, request.ReferenceYear, id))
        {
            throw new InvalidOperationException(
                "A population record already exists for this village and year.");
        }

        if (request.SourceId.HasValue &&
            !await _repository.SourceExistsAsync(request.SourceId.Value))
        {
            throw new ArgumentException("The specified source does not exist.");
        }

        _mapper.UpdateEntity(record, request);

        await _repository.SaveChangesAsync();

        return await GetByIdAsync(villageId, id);
    }

    public async Task<bool> DeleteAsync(int villageId, int id)
    {
        var record = await _repository.GetByIdAsync(villageId, id);
        if (record is null)
        {
            return false;
        }
        await _repository.DeleteAsync(record);
        await _repository.SaveChangesAsync();

        return true;
    }
}
