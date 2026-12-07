
namespace Qaryati.Application.Exceptions;

public sealed class VillageNotFoundException : Exception
{
    public VillageNotFoundException(int villageId) : base($"Village with ID {villageId} was not found.")
    {
    }
}
