using Qaryati.Domain.History;

namespace Qaryati.Domain.UnitTests;

public class HistoricalEventTests
{
    [Fact]
    public void NewHistoricalEvent_Defaults_AreExpected()
    {
        var evt = new HistoricalEvent();

        Assert.Equal(string.Empty, evt.Title);
        Assert.Equal(string.Empty, evt.Description);
        Assert.Null(evt.EventDate);
        Assert.False(evt.IsApproximateDate);
        Assert.Null(evt.SourceId);
        Assert.Null(evt.Source);
    }
}
