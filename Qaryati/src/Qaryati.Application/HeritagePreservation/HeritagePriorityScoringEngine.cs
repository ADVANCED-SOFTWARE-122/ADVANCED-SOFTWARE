using Qaryati.Contracts.DTO.Responses.Heritage;

namespace Qaryati.Application.HeritagePreservation;

public class HeritagePriorityScoringEngine
{
    public HeritagePriorityResponse Calculate(HeritagePriorityCandidate candidate, HeritagePriorityWeights weights)
    {
        double score = 0;
        double evidencePenalty = 0;
        var reasons = new List<string>();

        if (string.IsNullOrWhiteSpace(candidate.Description))
        {
            score += weights.MissingDescription;
            evidencePenalty += 30;
            reasons.Add("Heritage site description is missing.");
        }

        if (!HasValidCoordinates(candidate))
        {
            score += weights.MissingCoordinates;
            evidencePenalty += 20;
            reasons.Add("Heritage site coordinates are missing or invalid.");
        }

        if (candidate.VillageHistoricalSourceCount <= 0)
        {
            score += weights.MissingHistoricalSources;
            evidencePenalty += 30;
            reasons.Add("No historical sources are recorded for the village.");
        }

        if (candidate.VillageImageCount <= 0)
        {
            score += weights.MissingImages;
            evidencePenalty += 20;
            reasons.Add("No images are recorded for the village.");
        }

        double totalWeight = weights.MissingDescription + weights.MissingCoordinates + weights.MissingHistoricalSources + weights.MissingImages;

        if (!double.IsFinite(totalWeight) || totalWeight <= 0)
            throw new ArgumentException("Total weight must be positive and finite.");

        if (weights.MissingDescription < 0 || weights.MissingCoordinates < 0 || weights.MissingHistoricalSources < 0 || weights.MissingImages < 0)
            throw new ArgumentException("Weights cannot be negative.");

        double priorityScore = Math.Round(score / totalWeight * 100, 2);

        return new HeritagePriorityResponse
        {
            SiteId = candidate.SiteId,
            VillageId = candidate.VillageId,
            SiteName = candidate.SiteName,
            VillageName = candidate.VillageName,
            Governorate = candidate.Governorate,
            PriorityScore = priorityScore,
            PriorityLevel = GetPriorityLevel(priorityScore),
            EvidencePenalty = evidencePenalty,
            EvidenceConfidence = 100 - evidencePenalty,
            VillageHistoricalSourceCount = candidate.VillageHistoricalSourceCount,
            VillageImageCount = candidate.VillageImageCount,
            Reasons = reasons
        };
    }

    private static bool HasValidCoordinates(HeritagePriorityCandidate candidate)
    {
        return candidate.Latitude.HasValue && candidate.Longitude.HasValue && double.IsFinite(candidate.Latitude.Value) && double.IsFinite(candidate.Longitude.Value) && candidate.Latitude.Value >= -90 && candidate.Latitude.Value <= 90 && candidate.Longitude.Value >= -180 && candidate.Longitude.Value <= 180;
    }

    private static string GetPriorityLevel(double score)
    {
        if (score >= 70)
            return "High";

        if (score >= 40)
            return "Medium";

        return "Low";
    }
}
