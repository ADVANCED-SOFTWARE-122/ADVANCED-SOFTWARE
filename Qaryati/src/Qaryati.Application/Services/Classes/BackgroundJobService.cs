using System.Text.Json;
using Qaryati.Application.Jobs;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Jobs;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Jobs;

namespace Qaryati.Application.Services.Classes;

public class BackgroundJobService : IBackgroundJobService
{
    private const int MaxFileSize = 20 * 1024 * 1024;
    private const int MaxPayloadLength = 10000;
    private readonly IBackgroundJobRepository _repository;

    public BackgroundJobService(IBackgroundJobRepository repository)
    {
        _repository = repository;
    }
    public async Task<JobAcceptedResponse> EnqueueAsync(EnqueueJobRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateRequest(request);
        var nowUtc = DateTime.UtcNow;
        var requestHash = JobRequestHasher.ComputeHash(request);
        var job = new BackgroundJob
        {
            Type = request.Type,
            OwnerId = request.OwnerId,
            IdempotencyKey = request.IdempotencyKey.Trim(),
            RequestHash = requestHash,
            Payload = request.Payload,
            FileContent = request.FileContent,
            Status = BackgroundJobStatus.Pending,
            Progress = 0,
            AttemptCount = 0,
            MaxAttempts = 3,
            CreatedAtUtc = nowUtc,
            UpdatedAtUtc = nowUtc,
            NextAttemptAtUtc = nowUtc
        };
        var result = await _repository.EnqueueAsync(job, cancellationToken);

        if (!string.Equals(result.Job.RequestHash, requestHash, StringComparison.Ordinal))
            throw new JobIdempotencyConflictException();
        return new JobAcceptedResponse
        {
            JobId = result.Job.Id,
            Status = result.Job.Status.ToString(),
            StatusUrl = $"/api/v1/jobs/{result.Job.Id}",
            IsExistingJob = result.IsExistingJob
        };
    }

    public async Task<JobStatusResponse> GetStatusAsync(Guid jobId, Guid ownerId, CancellationToken cancellationToken = default)
    {
        if (jobId == Guid.Empty || ownerId == Guid.Empty)
            throw new JobNotFoundException();
        var job = await _repository.GetByIdAsync(jobId, ownerId, cancellationToken);
        if (job is null)
            throw new JobNotFoundException();
        return new JobStatusResponse
        {
            JobId = job.Id,
            JobType = job.Type.ToString(),
            Status = job.Status.ToString(),
            Progress = job.Progress,
            AttemptCount = job.AttemptCount,
            MaxAttempts = job.MaxAttempts,
            CreatedAtUtc = job.CreatedAtUtc,
            UpdatedAtUtc = job.UpdatedAtUtc,
            StartedAtUtc = job.StartedAtUtc,
            CompletedAtUtc = job.CompletedAtUtc,
            NextAttemptAtUtc = job.Status is BackgroundJobStatus.Pending or BackgroundJobStatus.RetryScheduled ? job.NextAttemptAtUtc : null,
            ErrorMessage = job.ErrorMessage,
            Result = job.Status == BackgroundJobStatus.Completed && !string.IsNullOrWhiteSpace(job.Result) ? JsonSerializer.Deserialize<JsonElement>(job.Result) : null
        };
    }

    private static void ValidateRequest(EnqueueJobRequest request)
    {
        if (request.OwnerId == Guid.Empty)
            throw new ArgumentException("A valid job owner is required.");
        if (!Enum.IsDefined(request.Type))
            throw new ArgumentException("Invalid job type.");
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey) || request.IdempotencyKey.Trim().Length > 200)
            throw new ArgumentException("The idempotency key must contain between 1 and 200 characters.");
        if (string.IsNullOrWhiteSpace(request.Payload) || request.Payload.Length > MaxPayloadLength)
            throw new ArgumentException("Invalid job payload.");
        if (request.FileContent is { Length: > MaxFileSize })
            throw new ArgumentException("The file size exceeds the maximum allowed size.");
        if (request.Type == BackgroundJobType.BulkImport && (request.FileContent is null || request.FileContent.Length == 0))
            throw new ArgumentException("A file is required for bulk import jobs.");
        if (request.Type == BackgroundJobType.GovernorateAnalytics && request.FileContent is not null)
            throw new ArgumentException("Analytics jobs do not accept files.");
    }
}
