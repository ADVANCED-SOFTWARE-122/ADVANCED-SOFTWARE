
namespace Qaryati.Application.Exceptions;

public sealed class DuplicateVillageRelationshipException : Exception
{
    public DuplicateVillageRelationshipException()
        : base("This village relationship already exists.") { }
}

