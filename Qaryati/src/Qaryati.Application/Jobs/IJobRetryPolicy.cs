namespace Qaryati.Application.Jobs;

public interface IJobRetryPolicy
{
    bool ShouldRetry(Exception exception, int attemptCount, int maxAttempts);
    TimeSpan GetDelay(int attemptCount);
}
