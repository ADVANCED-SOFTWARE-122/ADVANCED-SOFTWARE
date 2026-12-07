using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Enums;

namespace Qaryati.Domain.Jobs;

public class BackgroundJob
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public BackgroundJobType Type { get; set; }
    public BackgroundJobStatus Status { get; set; } = BackgroundJobStatus.Pending;
    public Guid OwnerId { get; set; }

    [Required]
    [MaxLength(200)]
    public string IdempotencyKey { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string RequestHash { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public byte[]? FileContent { get; set; }
    public string? Result { get; set; }

    [Range(0, 100)]
    public int Progress { get; set; }
    public int AttemptCount { get; set; }
    public int MaxAttempts { get; set; } = 3;

    [MaxLength(2000)]
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime NextAttemptAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime? LeaseExpiresAtUtc { get; set; }
    public Guid? LeaseToken { get; set; }
}
