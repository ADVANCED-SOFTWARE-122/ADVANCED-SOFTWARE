using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Domain.Jobs;

namespace Qaryati.Application.Jobs;

public class JobFailureHandler
{
    private readonly IBackgroundJobRepository _repository;
    private readonly IJobRetryPolicy _retryPolicy;

    public JobFailureHandler(IBackgroundJobRepository repository, IJobRetryPolicy retryPolicy)
    {
        _repository = repository;
        _retryPolicy = retryPolicy;
    }

    public async Task<bool> HandleAsync(BackgroundJob job, Exception exception, DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(job);
        ArgumentNullException.ThrowIfNull(exception);
        if (!job.LeaseToken.HasValue)
            throw new InvalidOperationException("The job does not have an active lease token.");

        if (exception is OperationCanceledException)
            throw exception;
        var errorMessage = GetSafeErrorMessage(exception);

        if (_retryPolicy.ShouldRetry(exception, job.AttemptCount, job.MaxAttempts))
        {
            var nextAttemptAtUtc = nowUtc.Add(_retryPolicy.GetDelay(job.AttemptCount));
            return await _repository.ScheduleRetryAsync(job.Id, job.LeaseToken.Value, errorMessage, nextAttemptAtUtc, nowUtc, cancellationToken);
        }
        return await _repository.MoveToDeadLetterAsync(job.Id, job.LeaseToken.Value, errorMessage, nowUtc, cancellationToken);
    }

    private static string GetSafeErrorMessage(Exception exception)
    {
        return exception switch
        {
            TransientJobException => "A temporary error occurred while processing the job.",
            TimeoutException => "The job execution timed out.",
            PermanentJobException => "The job could not be processed due to a permanent error.",
            ArgumentException => "The job contains invalid arguments.",
            FluentValidation.ValidationException => "The job contains invalid data.",
            _ => "An unexpected error occurred while processing the job."
        };
    }
}
