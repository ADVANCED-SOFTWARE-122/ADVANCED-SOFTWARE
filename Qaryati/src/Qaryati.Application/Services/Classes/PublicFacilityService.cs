
using FluentValidation;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Facilities.Interfaces;
using Qaryati.Application.Facilities.Mappers;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Contracts.DTO.Requests.Facilities;
using Qaryati.Contracts.DTO.Responses.Facilities;

namespace Qaryati.Application.Facilities.Classes;

public class PublicFacilityService : IPublicFacilityService
{
    private readonly IPublicFacilityRepository _repository;
    private readonly IVillageRepository _villageRepository;
    private readonly PublicFacilityMapper _mapper;

    private readonly IValidator<CreatePublicFacilityRequest> _createValidator;
    private readonly IValidator<UpdatePublicFacilityRequest> _updateValidator;

    public PublicFacilityService(
        IPublicFacilityRepository repository,
        IVillageRepository villageRepository,
        PublicFacilityMapper mapper,
        IValidator<CreatePublicFacilityRequest> createValidator,
        IValidator<UpdatePublicFacilityRequest> updateValidator)
    {
        _repository = repository;
        _villageRepository = villageRepository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<List<PublicFacilityResponse>> GetByVillageAsync(int villageId)
    {
        await EnsureVillageExistsAsync(villageId);

        var facilities = await _repository.GetByVillageAsync(villageId);

        return facilities.Select(_mapper.ToResponse).ToList();
    }

    public async Task<PublicFacilityResponse> GetByIdAsync(int villageId, int id)
    {
        var facility = await _repository.GetByIdAsync(villageId, id);

        if (facility is null)
            throw new PublicFacilityNotFoundException(villageId, id);

        return _mapper.ToResponse(facility);
    }

    public async Task<PublicFacilityResponse> CreateAsync(
        int villageId,
        CreatePublicFacilityRequest request)
    {
        await EnsureVillageExistsAsync(villageId);

        await _createValidator.ValidateAndThrowAsync(request);

        var facility = _mapper.ToEntity(villageId, request);

        await _repository.AddAsync(facility);
        await _repository.SaveChangesAsync();

        return await GetByIdAsync(villageId, facility.Id);
    }

    public async Task<PublicFacilityResponse> UpdateAsync(
        int villageId,
        int id,
        UpdatePublicFacilityRequest request)
    {
        var facility = await _repository.GetByIdAsync(villageId, id);

        if (facility is null)
            throw new PublicFacilityNotFoundException(villageId, id);

        await _updateValidator.ValidateAndThrowAsync(request);

        _mapper.UpdateEntity(facility, request);

        await _repository.SaveChangesAsync();

        return _mapper.ToResponse(facility);
    }

    public async Task DeleteAsync(int villageId, int id)
    {
        var facility = await _repository.GetByIdAsync(villageId, id);

        if (facility is null)
            throw new PublicFacilityNotFoundException(villageId, id);

        await _repository.DeleteAsync(facility);
        await _repository.SaveChangesAsync();
    }

    private async Task EnsureVillageExistsAsync(int villageId)
    {
        var village = await _villageRepository.GetByIdAsync(villageId);

        if (village is null)
            throw new VillageNotFoundException(villageId);
    }
}
