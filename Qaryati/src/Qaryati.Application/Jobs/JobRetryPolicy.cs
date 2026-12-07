namespace Qaryati.Application.Jobs;

public class JobRetryPolicy : IJobRetryPolicy
{
    private const int InitialDelaySeconds = 10;
    private const int MaximumDelaySeconds = 300;

    public bool ShouldRetry(Exception exception, int attemptCount, int maxAttempts)
    {
        ArgumentNullException.ThrowIfNull(exception);
        if (attemptCount < 1 || maxAttempts < 1 || attemptCount >= maxAttempts)
            return false;
        return exception is TransientJobException or TimeoutException;
    }
    public TimeSpan GetDelay(int attemptCount)
    {
        if (attemptCount < 1)
            throw new ArgumentOutOfRangeException(nameof(attemptCount));
        var delay = InitialDelaySeconds * Math.Pow(2, Math.Min(attemptCount - 1, 30));
        return TimeSpan.FromSeconds(Math.Min(delay, MaximumDelaySeconds));
    }
}
