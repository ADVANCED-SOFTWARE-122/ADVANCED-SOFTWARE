
namespace Qaryati.Application.Exceptions;

public sealed class RouteVillageMissingException(int villageId) : Exception($"Village {villageId} does not exist or has no valid coordinates.");
public sealed class RouteCostUnavailableException(string message) : Exception(message);
