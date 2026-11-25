
namespace Qaryati.Application.Exceptions;

public sealed class VillageRelationshipNotFoundException : Exception
{
    public VillageRelationshipNotFoundException(int villageId, int id)
        : base($"Relationship {id} was not found for village {villageId}.") { }
}
