
namespace Qaryati.Application.Exceptions;

public class EconomicActivityNotFoundException : Exception
{
    public EconomicActivityNotFoundException(
        int villageId,
        int activityId)
        : base(
            $"Economic activity with ID {activityId} was not found in village {villageId}.")
    {
    }
}
