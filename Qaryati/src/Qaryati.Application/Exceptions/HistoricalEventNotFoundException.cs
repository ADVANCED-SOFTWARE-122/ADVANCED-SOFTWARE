
namespace Qaryati.Application.Exceptions;

public sealed class HistoricalEventNotFoundException : Exception
{
    public HistoricalEventNotFoundException(int villageId, int eventId) : base(
 $"Historical event with ID {eventId} was not found " + $"in village {villageId}.")
    {
    }
}
