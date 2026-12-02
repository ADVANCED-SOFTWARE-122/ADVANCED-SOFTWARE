
namespace Qaryati.Contracts.DTO.Requests.PopulationForecasting;

public sealed class PopulationForecastRequest
{
    public string Strategy { get; set; } = "linear";
    public int HorizonYears { get; set; } = 5;
    public int? FromYear { get; set; }
    public int? ToYear { get; set; }
}
