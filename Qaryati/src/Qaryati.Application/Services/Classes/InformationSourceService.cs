
using Qaryati.Application.Services.Interfaces;
using Qaryati.Application.Sources.Interfaces;
using Qaryati.Application.Sources.Mappers;
using Qaryati.Contracts.DTO.Requests.Sources;
using Qaryati.Contracts.DTO.Responses.Sources;

namespace Qaryati.Application.Services.Classes;

public class InformationSourceService : IInformationSourceService
{
    private readonly IInformationSourceRepository _repository;
    private readonly InformationSourceMapper _mapper;

    public InformationSourceService(IInformationSourceRepository repository, InformationSourceMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<InformationSourceResponse>> GetAllAsync()
    {
        var sources = await _repository.GetAllAsync();
        return sources.Select(_mapper.ToResponse).ToList();
    }

    public async Task<InformationSourceResponse?> GetByIdAsync(int id)
    {
        var source = await _repository.GetByIdAsync(id);
        return source is null ? null : _mapper.ToResponse(source);
    }

    public async Task<InformationSourceResponse> CreateAsync(CreateInformationSourceRequest request)
    {
        var source = _mapper.ToEntity(request);
        await _repository.AddAsync(source);
        await _repository.SaveChangesAsync();
        return _mapper.ToResponse(source);
    }

    public async Task<InformationSourceResponse?> UpdateAsync(int id, UpdateInformationSourceRequest request)
    {
        var source = await _repository.GetByIdAsync(id);
        if (source is null) return null;
        _mapper.UpdateEntity(source, request);
        await _repository.SaveChangesAsync();
        return _mapper.ToResponse(source);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var source = await _repository.GetByIdAsync(id);

        if (source is null) return false;

        if (await _repository.HasRelationshipsAsync(id)) throw new InvalidOperationException("Cannot delete an information source that is being used.");
        await _repository.DeleteAsync(source);
        return true;
    }
}
