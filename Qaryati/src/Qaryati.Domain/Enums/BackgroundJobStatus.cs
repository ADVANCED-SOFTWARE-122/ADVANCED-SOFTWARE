namespace Qaryati.Domain.Enums;

public enum BackgroundJobStatus
{
    Pending,
    Processing,
    RetryScheduled,
    Completed,
    DeadLettered
}
