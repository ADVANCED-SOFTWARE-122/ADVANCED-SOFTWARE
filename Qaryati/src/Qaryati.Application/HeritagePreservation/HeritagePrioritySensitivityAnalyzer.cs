using Qaryati.Contracts.DTO.Responses.Heritage;

namespace Qaryati.Application.HeritagePreservation;

public class HeritagePrioritySensitivityAnalyzer
{
    private readonly HeritagePriorityScoringEngine _scoringEngine;

    public HeritagePrioritySensitivityAnalyzer(HeritagePriorityScoringEngine scoringEngine)
    {
        _scoringEngine = scoringEngine;
    }

    public List<HeritagePriorityResponse> Analyze(List<HeritagePriorityCandidate> candidates, HeritagePriorityWeights weights)
    {
        var baseline = RankCandidates(candidates, weights);

        foreach (var result in baseline)
        {
            result.MinimumScore = result.PriorityScore;
            result.MaximumScore = result.PriorityScore;
            result.MinimumRank = result.Rank;
            result.MaximumRank = result.Rank;
        }

        var baselineById = baseline.ToDictionary(x => x.SiteId);

        foreach (var scenario in GenerateScenarios(weights))
        {
            var scenarioResults = RankCandidates(candidates, scenario);

            foreach (var result in scenarioResults)
            {
                var original = baselineById[result.SiteId];

                original.MinimumScore = Math.Min(original.MinimumScore, result.PriorityScore);
                original.MaximumScore = Math.Max(original.MaximumScore, result.PriorityScore);
                original.MinimumRank = Math.Min(original.MinimumRank, result.Rank);
                original.MaximumRank = Math.Max(original.MaximumRank, result.Rank);
            }
        }

        foreach (var result in baseline)
        {
            result.RankingStable = result.MinimumRank == result.MaximumRank;
        }

        return baseline;
    }

    private List<HeritagePriorityResponse> RankCandidates(List<HeritagePriorityCandidate> candidates, HeritagePriorityWeights weights)
    {
        var results = candidates.Select(candidate => _scoringEngine.Calculate(candidate, weights)).OrderByDescending(x => x.PriorityScore).ThenBy(x => x.SiteId).ToList();

        for (int i = 0; i < results.Count; i++)
        {
            results[i].Rank = i > 0 && results[i].PriorityScore == results[i - 1].PriorityScore ? results[i - 1].Rank : i + 1;
        }

        return results;
    }

    private static List<HeritagePriorityWeights> GenerateScenarios(HeritagePriorityWeights weights)
    {
        var scenarios = new List<HeritagePriorityWeights>();

        foreach (double factor in new[] { 0.8, 1.2 })
        {
            scenarios.Add(new HeritagePriorityWeights
            {
                MissingDescription = weights.MissingDescription * factor,
                MissingCoordinates = weights.MissingCoordinates,
                MissingHistoricalSources = weights.MissingHistoricalSources,
                MissingImages = weights.MissingImages
            });

            scenarios.Add(new HeritagePriorityWeights
            {
                MissingDescription = weights.MissingDescription,
                MissingCoordinates = weights.MissingCoordinates * factor,
                MissingHistoricalSources = weights.MissingHistoricalSources,
                MissingImages = weights.MissingImages
            });

            scenarios.Add(new HeritagePriorityWeights
            {
                MissingDescription = weights.MissingDescription,
                MissingCoordinates = weights.MissingCoordinates,
                MissingHistoricalSources = weights.MissingHistoricalSources * factor,
                MissingImages = weights.MissingImages
            });

            scenarios.Add(new HeritagePriorityWeights
            {
                MissingDescription = weights.MissingDescription,
                MissingCoordinates = weights.MissingCoordinates,
                MissingHistoricalSources = weights.MissingHistoricalSources,
                MissingImages = weights.MissingImages * factor
            });
        }

        return scenarios;
    }
}
