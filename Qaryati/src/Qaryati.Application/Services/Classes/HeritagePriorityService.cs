using Qaryati.Application.HeritagePreservation;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Heritage;

namespace Qaryati.Application.Services.Classes;

public class HeritagePriorityService : IHeritagePriorityService
{
    private readonly IHeritagePriorityRepository _repository;
    private readonly HeritagePrioritySensitivityAnalyzer _sensitivityAnalyzer;

    public HeritagePriorityService(IHeritagePriorityRepository repository, HeritagePrioritySensitivityAnalyzer sensitivityAnalyzer)
    {
        _repository = repository;
        _sensitivityAnalyzer = sensitivityAnalyzer;
    }

    public async Task<HeritagePriorityReportResponse> GetPrioritiesAsync(CancellationToken cancellationToken = default)
    {
        var candidates = await _repository.GetCandidatesAsync(cancellationToken);

        var weights = new HeritagePriorityWeights();

        var priorities = _sensitivityAnalyzer.Analyze(candidates, weights);

        return new HeritagePriorityReportResponse
        {
            TotalSites = priorities.Count,
            Priorities = priorities,
            GeneratedAtUtc = DateTime.UtcNow,
            Disclaimer = "Decision-support recommendations, not final judgments of historical value. Scores reflect documentation gaps. Village-level sources and images do not establish site-specific evidence or physical condition. Evidence confidence indicates recorded data completeness, not verified source reliability."
        };
    }
}
