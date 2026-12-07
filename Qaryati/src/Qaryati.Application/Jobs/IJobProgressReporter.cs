namespace Qaryati.Application.Jobs;

public interface IJobProgressReporter
{
    Task ReportAsync(int progress, CancellationToken cancellationToken = default);
}
