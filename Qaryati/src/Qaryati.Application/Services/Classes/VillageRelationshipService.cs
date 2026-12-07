
using FluentValidation;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Application.Villages.Mappers;
using Qaryati.Contracts.DTO.Requests.VillageRelationships;
using Qaryati.Contracts.DTO.Responses.VillageRelationships;
using Qaryati.Domain.Enums;

namespace Qaryati.Application.Villages.Classes;

public class VillageRelationshipService : IVillageRelationshipService
{
    private readonly IVillageRelationshipRepository _repository;
    private readonly IVillageRepository _villageRepository;
    private readonly VillageRelationshipMapper _mapper;
    private readonly IValidator<CreateVillageRelationshipRequest> _createValidator;
    private readonly IValidator<UpdateVillageRelationshipRequest> _updateValidator;

    public VillageRelationshipService(IVillageRelationshipRepository repository, IVillageRepository villageRepository, VillageRelationshipMapper mapper, IValidator<CreateVillageRelationshipRequest> createValidator, IValidator<UpdateVillageRelationshipRequest> updateValidator)
    {
        _repository = repository;
        _villageRepository = villageRepository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<List<VillageRelationshipResponse>> GetAllAsync(int villageId)
    {
        await EnsureVillageExistsAsync(villageId);
        var relationships = await _repository.GetAllAsync(villageId);
        return relationships.Select(_mapper.ToResponse).ToList();
    }

    public async Task<VillageRelationshipResponse> GetByIdAsync(int villageId, int id)
    {
        var relationship = await _repository.GetByIdAsync(villageId, id);
        if (relationship is null) throw new VillageRelationshipNotFoundException(villageId, id);
        return _mapper.ToResponse(relationship);
    }

    public async Task<VillageRelationshipResponse> CreateAsync(int villageId, CreateVillageRelationshipRequest request)
    {
        await _createValidator.ValidateAndThrowAsync(request);
        await EnsureVillageExistsAsync(villageId);
        await ValidateRelationshipAsync(villageId, request.RelatedVillageId, (Qaryati.Domain.Enums.VillageRelationshipType)request.Type); var relationship = _mapper.ToEntity(villageId, request);
        await _repository.AddAsync(relationship);
        await _repository.SaveChangesAsync();
        return await GetByIdAsync(villageId, relationship.Id);
    }

    public async Task<VillageRelationshipResponse> UpdateAsync(int villageId, int id, UpdateVillageRelationshipRequest request)
    {
        var relationship = await _repository.GetByIdAsync(villageId, id);
        if (relationship is null) throw new VillageRelationshipNotFoundException(villageId, id);
        await _updateValidator.ValidateAndThrowAsync(request);
        await ValidateRelationshipAsync(villageId, request.RelatedVillageId, (Qaryati.Domain.Enums.VillageRelationshipType)request.Type); _mapper.UpdateEntity(relationship, request);
        await _repository.SaveChangesAsync();
        var relatedVillage = await _villageRepository.GetByIdAsync(request.RelatedVillageId);
        var response = _mapper.ToResponse(relationship);
        response.RelatedVillageName = relatedVillage!.Name;
        return response;
    }

    public async Task DeleteAsync(int villageId, int id)
    {
        var relationship = await _repository.GetByIdAsync(villageId, id);
        if (relationship is null) throw new VillageRelationshipNotFoundException(villageId, id);
        _repository.Delete(relationship);
        await _repository.SaveChangesAsync();
    }

    private async Task EnsureVillageExistsAsync(int villageId)
    {
        if (await _villageRepository.GetByIdAsync(villageId) is null) throw new VillageNotFoundException(villageId);
    }

    private async Task ValidateRelationshipAsync(int villageId, int relatedVillageId, VillageRelationshipType type, int? excludeId = null)
    {
        if (villageId == relatedVillageId) throw new ValidationException("A village cannot have a relationship with itself.");
        await EnsureVillageExistsAsync(relatedVillageId);
        if (await _repository.ExistsAsync(villageId, relatedVillageId, type, excludeId)) throw new DuplicateVillageRelationshipException();
    }
}
