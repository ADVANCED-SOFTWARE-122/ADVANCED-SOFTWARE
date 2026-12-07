using Qaryati.Domain.Enums;

namespace Qaryati.Application.Jobs;

public class EnqueueJobRequest
{
    public BackgroundJobType Type { get; set; }
    public Guid OwnerId { get; set; }
    public string IdempotencyKey { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public byte[]? FileContent { get; set; }
}
