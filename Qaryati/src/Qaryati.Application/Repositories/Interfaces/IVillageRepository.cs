using Qaryati.Domain.Villages;
namespace Qaryati.Application.Repositories.Interfaces;

public interface IVillageRepository
{
    Task<List<Village>> GetAllAsync();
    Task<Village?> GetByIdAsync(int id);
    Task<bool> SlugExistsAsync(string slug);
    Task AddAsync(Village village);
    Task SaveChangesAsync();
}