
using Moq;
using Xunit;
using Qaryati.Application.Services.Classes;
using Qaryati.Application.Sources.Interfaces;
using Qaryati.Application.Sources.Mappers;
using Qaryati.Domain.Sources;

namespace Qaryati.Application.UnitTests.Services;

public class InformationSourceServiceTests
{
    private readonly Mock<IInformationSourceRepository> _repository = new();
    private readonly InformationSourceMapper _mapper = new();

    private InformationSourceService Create()
    {
        return new InformationSourceService(_repository.Object, _mapper);
    }

    [Fact]
    public async Task GetAllAsync_NoSources_ReturnsEmptyList()
    {
        _repository.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<InformationSource>());

        var result = await Create().GetAllAsync();

        Assert.NotNull(result);
        Assert.Empty(result);

        _repository.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_OneSource_ReturnsOneSource()
    {
        var source = new InformationSource
        {
            Id = 1,
            Title = "Village History",
            Publisher = "Local Archive",
            Url = "https://example.com",
            PublishedAtUtc = new DateTime(2025, 1, 1),
            AccessedAtUtc = new DateTime(2025, 1, 2),
            Notes = "Historical information"
        };

        _repository.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<InformationSource> { source });

        var result = await Create().GetAllAsync();

        Assert.Single(result);
        Assert.Equal(source.Id, result[0].Id);
        Assert.Equal(source.Title, result[0].Title);
        Assert.Equal(source.Publisher, result[0].Publisher);
        Assert.Equal(source.Url, result[0].Url);
        Assert.Equal(source.PublishedAtUtc, result[0].PublishedAtUtc);
        Assert.Equal(source.AccessedAtUtc, result[0].AccessedAtUtc);
        Assert.Equal(source.Notes, result[0].Notes);

        _repository.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_MultipleSources_ReturnsAllSources()
    {
        var sources = new List<InformationSource>
    {
        new InformationSource
        {
            Id = 1,
            Title = "Village History",
            Publisher = "Local Archive"
        },
        new InformationSource
        {
            Id = 2,
            Title = "Population Statistics",
            Publisher = "Statistics Bureau"
        },
        new InformationSource
        {
            Id = 3,
            Title = "Geography Report",
            Publisher = "Research Center"
        }
    };

        _repository.Setup(x => x.GetAllAsync())
            .ReturnsAsync(sources);

        var result = await Create().GetAllAsync();

        Assert.Equal(3, result.Count);

        Assert.Equal(1, result[0].Id);
        Assert.Equal("Village History", result[0].Title);

        Assert.Equal(2, result[1].Id);
        Assert.Equal("Population Statistics", result[1].Title);

        Assert.Equal(3, result[2].Id);
        Assert.Equal("Geography Report", result[2].Title);

        _repository.Verify(x => x.GetAllAsync(), Times.Once);
    }


    [Fact]
    public async Task GetByIdAsync_SourceDoesNotExist_ReturnsNull()
    {
        int id = 1;

        _repository.Setup(x => x.GetByIdAsync(id))
            .ReturnsAsync((InformationSource?)null);

        var result = await Create().GetByIdAsync(id);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByIdAsync_SourceExists_ReturnsSource()
    {
        int id = 1;

        var source = new InformationSource
        {
            Id = id,
            Title = "Village History",
            Publisher = "Local Archive",
            Url = "https://example.com",
            PublishedAtUtc = new DateTime(2025, 1, 1),
            AccessedAtUtc = new DateTime(2025, 1, 2),
            Notes = "Historical information"
        };

        _repository.Setup(x => x.GetByIdAsync(id))
            .ReturnsAsync(source);

        var result = await Create().GetByIdAsync(id);

        Assert.NotNull(result);
        Assert.Equal(source.Id, result.Id);
        Assert.Equal(source.Title, result.Title);
        Assert.Equal(source.Publisher, result.Publisher);
        Assert.Equal(source.Url, result.Url);
        Assert.Equal(source.PublishedAtUtc, result.PublishedAtUtc);
        Assert.Equal(source.AccessedAtUtc, result.AccessedAtUtc);
        Assert.Equal(source.Notes, result.Notes);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
    }


}
