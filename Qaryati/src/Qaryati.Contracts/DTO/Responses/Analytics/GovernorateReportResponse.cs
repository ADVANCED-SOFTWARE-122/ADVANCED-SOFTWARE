namespace Qaryati.Contracts.DTO.Responses.Analytics;

public class GovernorateReportResponse
{
    public string Governorate { get; set; } = string.Empty;
    public int TotalVillages { get; set; }
    public long TotalPopulation { get; set; }
    public int VillagesWithPopulation { get; set; }
    public double? TotalArea { get; set; }
    public double? PopulationDensity { get; set; }
    public int VillagesWithDensityData { get; set; }
    public int TotalFacilities { get; set; }
    public List<FacilityDistributionResponse> FacilityDistribution { get; set; } = [];
    public int VillagesWithSources { get; set; }
    public int TotalSources { get; set; }
    public double SourceCoveragePercentage { get; set; }
    public DateTime GeneratedAtUtc { get; set; }
}
