
using Qaryati.Domain.Facilities;

namespace Qaryati.Application.Facilities.Interfaces;

public interface IPublicFacilityRepository
{
    Task<List<PublicFacility>> GetByVillageAsync(int villageId);

    Task<PublicFacility?> GetByIdAsync(int villageId, int id);

    Task AddAsync(PublicFacility facility);

    Task DeleteAsync(PublicFacility facility);

    Task SaveChangesAsync();
}
