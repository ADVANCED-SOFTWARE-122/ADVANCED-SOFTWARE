using Qaryati.Application.HeritagePreservation;

namespace Qaryati.Application.Repositories.Interfaces;

public interface IHeritagePriorityRepository
{
    Task<List<HeritagePriorityCandidate>> GetCandidatesAsync(CancellationToken cancellationToken = default);
}
