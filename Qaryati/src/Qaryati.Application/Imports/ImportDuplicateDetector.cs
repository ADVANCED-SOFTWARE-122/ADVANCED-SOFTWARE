namespace Qaryati.Application.Imports;

public class ImportDuplicateDetector
{
    private readonly HashSet<string> _villageSlugs =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly HashSet<(int VillageId, int Year)>
        _populationRecords = new();

    public bool IsVillageDuplicate(string slug)
    {
        return !_villageSlugs.Add(slug.Trim());
    }

    public bool IsPopulationDuplicate(
        int villageId,
        int referenceYear)
    {
        return !_populationRecords.Add(
            (villageId, referenceYear));
    }
}
