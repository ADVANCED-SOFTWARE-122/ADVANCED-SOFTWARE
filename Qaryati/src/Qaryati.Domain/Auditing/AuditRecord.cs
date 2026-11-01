
using Qaryati.Domain.Enums;

namespace Qaryati.Domain.Auditing;

public class AuditRecord
{
    public int Id { get; private set; }

    public string EntityType { get; private set; } = string.Empty;

    public int EntityId { get; private set; }

    public AuditAction Action { get; private set; }

    public string? ChangedBy { get; private set; }

    public DateTime ChangedAt { get; private set; }

    private AuditRecord() { }

    public AuditRecord(string entityType, int entityId, AuditAction action, string? changedBy = null)
    {
        EntityType = entityType;
        EntityId = entityId;
        Action = action;
        ChangedBy = changedBy;
        ChangedAt = DateTime.UtcNow;
    }
}
