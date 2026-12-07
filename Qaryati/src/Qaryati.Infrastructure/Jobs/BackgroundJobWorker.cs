using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Qaryati.Application.Jobs;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Domain.Jobs;

namespace Qaryati.Infrastructure.Jobs;

public class BackgroundJobWorker : BackgroundService
{
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan LeaseDuration = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan HeartbeatInterval = TimeSpan.FromSeconds(30);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BackgroundJobWorker> _logger;

    public BackgroundJobWorker(IServiceScopeFactory scopeFactory, ILogger<BackgroundJobWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var job = await ClaimJobAsync(stoppingToken);

                if (job is null)
                {
                    await Task.Delay(PollingInterval, stoppingToken);
                    continue;
                }

                await ProcessJobAsync(job, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError("Background job worker encountered an error of type {ErrorType}.", exception.GetType().Name);

                await Task.Delay(PollingInterval, stoppingToken);
            }
        }
    }

    private async Task<BackgroundJob?> ClaimJobAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IBackgroundJobRepository>();
        var nowUtc = DateTime.UtcNow;
        await repository.RecoverExpiredJobsAsync(nowUtc, cancellationToken);

        return await repository.ClaimNextAsync(nowUtc, LeaseDuration, cancellationToken);
    }

    private async Task ProcessJobAsync(BackgroundJob job, CancellationToken stoppingToken)
    {
        if (!job.LeaseToken.HasValue)
            throw new InvalidOperationException("The claimed job does not have a lease token.");

        using var executionCancellation = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        var heartbeatTask = MaintainLeaseAsync(job, executionCancellation);
        Exception? failure = null;

        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var executor = scope.ServiceProvider.GetRequiredService<IBackgroundJobExecutor>();
            var progressReporter = new ScopedJobProgressReporter(_scopeFactory, job.Id, job.LeaseToken.Value);

            _logger.LogInformation("Processing job {JobId}, type {JobType}, attempt {AttemptCount}.", job.Id, job.Type, job.AttemptCount);

            await executor.ExecuteAsync(job, progressReporter, executionCancellation.Token);

            _logger.LogInformation("Job {JobId} completed successfully.", job.Id);
        }
        catch (OperationCanceledException) when (executionCancellation.IsCancellationRequested)
        {
            _logger.LogWarning("Execution of job {JobId} was cancelled.", job.Id);
        }
        catch (OperationCanceledException exception)
        {
            failure = new TransientJobException("Job execution was unexpectedly cancelled.", exception);
            _logger.LogWarning("Job {JobId} was unexpectedly cancelled.", job.Id);
        }
        catch (JobLeaseLostException)
        {
            _logger.LogWarning("The worker lost ownership of job {JobId}.", job.Id);
        }
        catch (Exception exception)
        {
            failure = exception;

            _logger.LogWarning("Job {JobId} failed with error type {ErrorType}.", job.Id, exception.GetType().Name);
        }
        finally
        {
            await executionCancellation.CancelAsync();
            await heartbeatTask;
        }

        if (failure is not null && !stoppingToken.IsCancellationRequested)
            await HandleFailureAsync(job, failure, stoppingToken);
    }

    private async Task MaintainLeaseAsync(BackgroundJob job, CancellationTokenSource executionCancellation)
    {
        try
        {
            using var timer = new PeriodicTimer(HeartbeatInterval);
            while (await timer.WaitForNextTickAsync(executionCancellation.Token))
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var repository = scope.ServiceProvider.GetRequiredService<IBackgroundJobRepository>();
                var nowUtc = DateTime.UtcNow;
                var renewed = await repository.RenewLeaseAsync(job.Id, job.LeaseToken!.Value, nowUtc, nowUtc.Add(LeaseDuration), executionCancellation.Token);

                if (!renewed)
                {
                    await executionCancellation.CancelAsync();
                    return;
                }
            }
        }
        catch (OperationCanceledException) when (executionCancellation.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            _logger.LogWarning("Lease renewal failed for job {JobId}, error type {ErrorType}.", job.Id, exception.GetType().Name);
            await executionCancellation.CancelAsync();
        }
    }

    private async Task HandleFailureAsync(BackgroundJob job, Exception exception, CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var failureHandler = scope.ServiceProvider.GetRequiredService<JobFailureHandler>();
        var updated = await failureHandler.HandleAsync(job, exception, DateTime.UtcNow, cancellationToken);

        if (!updated)
            _logger.LogWarning("Failure status could not be updated for job {JobId}.", job.Id);
    }
}
