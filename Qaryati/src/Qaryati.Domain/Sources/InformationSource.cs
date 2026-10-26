
using System.ComponentModel.DataAnnotations;

namespace Qaryati.Domain.Sources;

public class InformationSource
{
    public int Id { get; private set; }

    [Required]
    [MaxLength(300)]
    public string Title { get; private set; } = string.Empty;

    [MaxLength(200)]
    public string? Publisher { get; private set; }

    [Url]
    [MaxLength(2000)]
    public string? Url { get; private set; }
    public DateTime? PublishedAtUtc { get; private set; }
    public DateTime AccessedAtUtc { get; private set; }

    private InformationSource() { }

    public InformationSource(string title,string? publisher = null,string? url = null,DateTime? publishedAtUtc = null )
    { 
        Title = title;
        Publisher = publisher;
        Url = url;
        PublishedAtUtc = publishedAtUtc;
        AccessedAtUtc = DateTime.UtcNow;
    }       
}
