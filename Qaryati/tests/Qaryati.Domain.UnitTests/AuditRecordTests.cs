using Qaryati.Domain.Auditing;
using Qaryati.Domain.Enums;

namespace Qaryati.Domain.UnitTests;

public class AuditRecordTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var before = DateTime.UtcNow;

        var record = new AuditRecord("Village", 42, AuditAction.Created, "user-1");

        var after = DateTime.UtcNow;
        Assert.Equal("Village", record.EntityType);
        Assert.Equal(42, record.EntityId);
        Assert.Equal(AuditAction.Created, record.Action);
        Assert.Equal("user-1", record.ChangedBy);
        Assert.InRange(record.ChangedAt, before, after);
    }

    [Fact]
    public void Constructor_NullChangedBy_Allowed()
    {
        var record = new AuditRecord("Village", 1, AuditAction.Updated);

        Assert.Null(record.ChangedBy);
    }
}
