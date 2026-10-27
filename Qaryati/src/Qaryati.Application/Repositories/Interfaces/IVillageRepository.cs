
using Qaryati.Domain.Villages;

namespace Qaryati.Application.Repositories.Interfaces;

public interface IVillageRepository
{
    Task<List<Village>> GetAllAsync(string? search,string? governorate,int page,int pageSize);
    Task<int> CountAsync(string? search,string? governorate);
    Task<Village?> GetByIdAsync(int id);
    Task<bool> SlugExistsAsync(string slug);
    Task AddAsync(Village village);
    Task SaveChangesAsync();
    Task<Village?> GetByIdForUpdateAsync(int id);
    Task<bool> DeleteAsync(int id);
}
