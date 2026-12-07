namespace Qaryati.Application.Villages.Interfaces;

public interface IVillageImageStorage
{
    Task<string> SaveAsync(Stream stream, string extension);

    Task<Stream?> OpenReadAsync(string fileName);

    Task DeleteAsync(string fileName);
}
