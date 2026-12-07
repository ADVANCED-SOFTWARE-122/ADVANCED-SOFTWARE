
using Qaryati.Domain.Sources;

namespace Qaryati.Application.Sources.Interfaces;

public interface IInformationSourceRepository
{
    Task<List<InformationSource>> GetAllAsync();

    Task<InformationSource?> GetByIdAsync(int id);

    Task AddAsync(InformationSource source);

    Task<bool> ExistsAsync(int id);

    Task<bool> HasRelationshipsAsync(int id);

    Task SaveChangesAsync();

    Task DeleteAsync(InformationSource source);
}
