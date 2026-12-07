
namespace Qaryati.Application.Exceptions;

public sealed class HeritageSiteNotFoundException : Exception
{
    public HeritageSiteNotFoundException(int villageId, int siteId) : base(
            $"Heritage site with ID {siteId} was not found " +
            $"in village {villageId}.")
    {
    }
}
