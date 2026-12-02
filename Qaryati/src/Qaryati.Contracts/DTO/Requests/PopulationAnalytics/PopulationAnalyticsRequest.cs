
namespace Qaryati.Contracts.DTO.Requests.PopulationAnalytics;

public sealed class PopulationAnalyticsRequest
{
    public string Strategy { get; set; } = "annualized";
    public int? FromYear { get; set; }
    public int? ToYear { get; set; }
}

public sealed class ComparePopulationGrowthRequest : PopulationAnalyticsRequestBase
{
}

public class PopulationAnalyticsRequestBase
{
    public List<int> VillageIds { get; set; } = [];
    public string Strategy { get; set; } = "annualized";
    public int? FromYear { get; set; }
    public int? ToYear { get; set; }
}
