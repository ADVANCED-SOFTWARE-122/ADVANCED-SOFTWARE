namespace Qaryati.Application.Jobs;

public class JobIdempotencyConflictException : Exception
{
    public JobIdempotencyConflictException() : base("The idempotency key has already been used for a different request.")
    {
    }
}
