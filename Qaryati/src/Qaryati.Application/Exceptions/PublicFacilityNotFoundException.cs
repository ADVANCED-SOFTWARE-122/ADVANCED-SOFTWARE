
namespace Qaryati.Application.Exceptions;

public class PublicFacilityNotFoundException : Exception
{
    public PublicFacilityNotFoundException(int villageId, int facilityId)
        : base(
            $"Public facility with ID {facilityId} was not found in village {villageId}.")
    {
    }
}
