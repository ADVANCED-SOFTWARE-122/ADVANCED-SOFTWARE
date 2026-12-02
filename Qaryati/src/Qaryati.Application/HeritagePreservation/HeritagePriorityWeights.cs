namespace Qaryati.Application.HeritagePreservation;

public class HeritagePriorityWeights
{
    public double MissingDescription { get; set; } = 40;
    public double MissingCoordinates { get; set; } = 30;
    public double MissingHistoricalSources { get; set; } = 20;
    public double MissingImages { get; set; } = 10;
}
