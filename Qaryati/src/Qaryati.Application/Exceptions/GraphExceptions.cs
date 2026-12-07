
namespace Qaryati.Application.VillageGraph;

public sealed class GraphVillageNotFoundException(int id) : Exception($"Village {id} was not found.");
public sealed class InvalidGraphQueryException(string message) : Exception(message);
