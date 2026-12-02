using Qaryati.Contracts.Enums.Facilities;

namespace Qaryati.Contracts.DTO.Responses.Analytics;

public class FacilityDistributionResponse
{
    public FacilityType Type { get; set; }
    public int Count { get; set; }
    public double Percentage { get; set; }
}
