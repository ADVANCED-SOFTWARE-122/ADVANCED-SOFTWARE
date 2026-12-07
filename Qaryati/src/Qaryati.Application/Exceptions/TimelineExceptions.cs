
namespace Qaryati.Application.HistoryTimeline;

public sealed class TimelineVillageNotFoundException(int id) : Exception($"Village {id} was not found.");
