using System.ComponentModel.DataAnnotations;

namespace Qaryati.Domain.History;

public class HistoricalEvent
{
    public int Id { get; private set; }

    public int VillageId { get; private set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; private set; } = string.Empty;

    [Required]
    public string Description { get; private set; } = string.Empty;
    public DateTime? EventDate { get; private set; }
    public bool IsApproximateDate { get; private set; }
    private HistoricalEvent() { }

    public HistoricalEvent(int villageId, string title, string description, DateTime? eventDate = null, bool isApproximateDate = false)
    {
        VillageId = villageId;
        Title = title;
        Description = description;
        EventDate = eventDate;
        IsApproximateDate = isApproximateDate;
    }
}
