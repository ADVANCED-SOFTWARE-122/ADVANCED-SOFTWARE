
using Moq;
using Xunit;
using Qaryati.Application.Services.Classes;
using Qaryati.Application.Sources.Interfaces;
using Qaryati.Application.Sources.Mappers;
using Qaryati.Domain.Sources;
using Qaryati.Contracts.DTO.Requests.Sources;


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
        _repository.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<InformationSource>());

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

        _repository.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<InformationSource> { source });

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

        _repository.Setup(x => x.GetAllAsync()).ReturnsAsync(sources);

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
        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((InformationSource?)null);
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

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(source);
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


    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesSourceSuccessfully()
    {
        var request = new CreateInformationSourceRequest
        {
            Title = "Village History",
            Publisher = "Local Archive",
            Url = "https://example.com",
            PublishedAtUtc = new DateTime(2025, 1, 1),
            Notes = "Historical information"
        };

        InformationSource? addedSource = null;
        _repository.Setup(x => x.AddAsync(It.IsAny<InformationSource>())).Callback<InformationSource>(source => addedSource = source).Returns(Task.CompletedTask);

        var before = DateTime.UtcNow;

        var result = await Create().CreateAsync(request);

        var after = DateTime.UtcNow;

        Assert.NotNull(result);
        Assert.Equal(request.Title, result.Title);
        Assert.Equal(request.Publisher, result.Publisher);
        Assert.Equal(request.Url, result.Url);
        Assert.Equal(request.PublishedAtUtc, result.PublishedAtUtc);
        Assert.Equal(request.Notes, result.Notes);
        Assert.InRange(result.AccessedAtUtc, before, after);

        Assert.NotNull(addedSource);
        Assert.Equal(request.Title, addedSource.Title);

        _repository.Verify(x => x.AddAsync(It.IsAny<InformationSource>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_OptionalFieldsNull_CreatesSourceSuccessfully()
    {
        var request = new CreateInformationSourceRequest
        {
            Title = "Village History",
            Publisher = null,
            Url = null,
            PublishedAtUtc = null,
            Notes = null
        };
        _repository.Setup(x => x.AddAsync(It.IsAny<InformationSource>())).Returns(Task.CompletedTask);

        var result = await Create().CreateAsync(request);

        Assert.NotNull(result);
        Assert.Equal(request.Title, result.Title);
        Assert.Null(result.Publisher);
        Assert.Null(result.Url);
        Assert.Null(result.PublishedAtUtc);
        Assert.Null(result.Notes);

        _repository.Verify(x => x.AddAsync(It.IsAny<InformationSource>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_SourceDoesNotExist_ReturnsNull()
    {
        int id = 1;
        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((InformationSource?)null);

        var result = await Create().UpdateAsync(id, null!);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_SourceExists_UpdatesSuccessfully()
    {
        int id = 1;

        var source = new InformationSource
        {
            Id = id,
            Title = "Old Title",
            Publisher = "Old Publisher",
            Url = "https://old.com",
            PublishedAtUtc = new DateTime(2024, 1, 1),
            AccessedAtUtc = new DateTime(2024, 1, 2),
            Notes = "Old Notes"
        };

        var request = new UpdateInformationSourceRequest
        {
            Title = "New Title",
            Publisher = "New Publisher",
            Url = "https://new.com",
            PublishedAtUtc = new DateTime(2025, 1, 1),
            Notes = "New Notes"
        };

        _repository.Setup(x => x.GetByIdAsync(id))
            .ReturnsAsync(source);

        var before = DateTime.UtcNow;

        var result = await Create().UpdateAsync(id, request);

        var after = DateTime.UtcNow;

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal(request.Title, result.Title);
        Assert.Equal(request.Publisher, result.Publisher);
        Assert.Equal(request.Url, result.Url);
        Assert.Equal(request.PublishedAtUtc, result.PublishedAtUtc);
        Assert.Equal(request.Notes, result.Notes);
        Assert.InRange(result.AccessedAtUtc, before, after);

        Assert.Equal(request.Title, source.Title);
        Assert.Equal(request.Publisher, source.Publisher);
        Assert.Equal(request.Url, source.Url);
        Assert.Equal(request.PublishedAtUtc, source.PublishedAtUtc);
        Assert.Equal(request.Notes, source.Notes);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_OptionalFieldsNull_UpdatesSuccessfully()
    {
        int id = 1;
        var source = new InformationSource
        {
            Id = id,
            Title = "Old Title",
            Publisher = "Old Publisher",
            Url = "https://old.com",
            PublishedAtUtc = new DateTime(2024, 1, 1),
            Notes = "Old Notes"
        };

        var request = new UpdateInformationSourceRequest
        {
            Title = "Updated Title",
            Publisher = null,
            Url = null,
            PublishedAtUtc = null,
            Notes = null
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(source);
        var result = await Create().UpdateAsync(id, request);
        Assert.NotNull(result);
        Assert.Equal(request.Title, result.Title);
        Assert.Null(result.Publisher);
        Assert.Null(result.Url);
        Assert.Null(result.PublishedAtUtc);
        Assert.Null(result.Notes);
        Assert.Null(source.Publisher);
        Assert.Null(source.Url);
        Assert.Null(source.PublishedAtUtc);
        Assert.Null(source.Notes);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }


    [Fact]
    public async Task DeleteAsync_SourceDoesNotExist_ReturnsFalse()
    {
        int id = 1;

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((InformationSource?)null);

        var result = await Create().DeleteAsync(id);

        Assert.False(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_SourceHasRelationships_ThrowsException()
    {
        int id = 1;

        var source = new InformationSource
        {
            Id = id,
            Title = "Village History"
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(source);
        _repository.Setup(x => x.HasRelationshipsAsync(id)).ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Create().DeleteAsync(id)
        );

        Assert.Equal("Cannot delete an information source that is being used.", exception.Message);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.HasRelationshipsAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_SourceExistsWithoutRelationships_DeletesSuccessfully()
    {
        int id = 1;

        var source = new InformationSource
        {
            Id = id,
            Title = "Village History"
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(source);
        _repository.Setup(x => x.HasRelationshipsAsync(id)).ReturnsAsync(false);
        _repository.Setup(x => x.DeleteAsync(source)).Returns(Task.CompletedTask);

        var result = await Create().DeleteAsync(id);

        Assert.True(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.HasRelationshipsAsync(id), Times.Once);
        _repository.Verify(x => x.DeleteAsync(source), Times.Once);
        _repository.VerifyNoOtherCalls();
    }


}
