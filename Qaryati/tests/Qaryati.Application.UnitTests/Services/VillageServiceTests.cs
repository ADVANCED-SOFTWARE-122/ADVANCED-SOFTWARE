
using Moq;
using Xunit;
using Qaryati.Application.Services.Classes;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Contracts.DTO.Requests.Villages;
using Qaryati.Contracts.Enums.Villages;
using Qaryati.Domain.Villages;

namespace Qaryati.Application.UnitTests.Services;

public class VillageServiceTests
{
    private readonly Mock<IVillageRepository> _repository = new();

    private VillageService Create()
    {
        return new VillageService(_repository.Object);
    }


    [Fact]
    public async Task GetAllAsync_NoVillages_ReturnsEmptyPage()
    {
        var request = new VillageQueryRequest();

        _repository.Setup(x => x.GetAllAsync(request.Search, request.Governorate, request.Page, request.PageSize, request.SortBy, request.SortDirection)).ReturnsAsync(new List<Village>());
        _repository.Setup(x => x.CountAsync(request.Search, request.Governorate)).ReturnsAsync(0);

        var result = await Create().GetAllAsync(request);

        Assert.NotNull(result);
        Assert.Empty(result.Items);
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);

        _repository.Verify(x => x.GetAllAsync(request.Search, request.Governorate, request.Page, request.PageSize, request.SortBy, request.SortDirection), Times.Once);
        _repository.Verify(x => x.CountAsync(request.Search, request.Governorate), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_VillagesExist_ReturnsMappedVillages()
    {
        var request = new VillageQueryRequest();

        var createdAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var updatedAt = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc);

        var villages = new List<Village>
    {
        new Village
        {
            Id = 1,
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus",
            Description = "First village",
            CreatedAtUtc = createdAt,
            UpdatedAtUtc = updatedAt
        },
        new Village
        {
            Id = 2,
            Name = "Asira",
            Slug = "asira",
            Governorate = "Nablus",
            Description = null,
            CreatedAtUtc = createdAt,
            UpdatedAtUtc = updatedAt
        }
    };

        _repository.Setup(x => x.GetAllAsync(request.Search, request.Governorate, request.Page, request.PageSize, request.SortBy, request.SortDirection)).ReturnsAsync(villages);
        _repository.Setup(x => x.CountAsync(request.Search, request.Governorate)).ReturnsAsync(2);

        var result = await Create().GetAllAsync(request);

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(1, result.TotalPages);

        for (int i = 0; i < villages.Count; i++)
        {
            Assert.Equal(villages[i].Id, result.Items[i].Id);
            Assert.Equal(villages[i].Name, result.Items[i].Name);
            Assert.Equal(villages[i].Slug, result.Items[i].Slug);
            Assert.Equal(villages[i].Governorate, result.Items[i].Governorate);
            Assert.Equal(villages[i].Description, result.Items[i].Description);
            Assert.Equal(villages[i].CreatedAtUtc, result.Items[i].CreatedAtUtc);
            Assert.Equal(villages[i].UpdatedAtUtc, result.Items[i].UpdatedAtUtc);
        }

        _repository.Verify(x => x.GetAllAsync(request.Search, request.Governorate, request.Page, request.PageSize, request.SortBy, request.SortDirection), Times.Once);
        _repository.Verify(x => x.CountAsync(request.Search, request.Governorate), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_MultiplePages_CalculatesTotalPagesCorrectly()
    {
        var request = new VillageQueryRequest
        {
            Page = 1,
            PageSize = 10
        };

        _repository.Setup(x => x.GetAllAsync(request.Search, request.Governorate, request.Page, request.PageSize, request.SortBy, request.SortDirection)).ReturnsAsync(new List<Village>());
        _repository.Setup(x => x.CountAsync(request.Search, request.Governorate)).ReturnsAsync(25);

        var result = await Create().GetAllAsync(request);

        Assert.Equal(25, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);

        _repository.Verify(x => x.GetAllAsync(request.Search, request.Governorate, request.Page, request.PageSize, request.SortBy, request.SortDirection), Times.Once);
        _repository.Verify(x => x.CountAsync(request.Search, request.Governorate), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_WithSearch_PassesSearchToRepository()
    {
        var request = new VillageQueryRequest
        {
            Search = "Nablus"
        };

        _repository.Setup(x => x.GetAllAsync("Nablus", null, 1, 10, VillageSortBy.Name, SortDirection.Asc)).ReturnsAsync(new List<Village>());
        _repository.Setup(x => x.CountAsync("Nablus", null)).ReturnsAsync(0);

        var result = await Create().GetAllAsync(request);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);

        _repository.Verify(x => x.GetAllAsync("Nablus", null, 1, 10, VillageSortBy.Name, SortDirection.Asc), Times.Once);
        _repository.Verify(x => x.CountAsync("Nablus", null), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_WithGovernorate_PassesGovernorateToRepository()
    {
        var request = new VillageQueryRequest
        {
            Governorate = "Nablus"
        };

        _repository.Setup(x => x.GetAllAsync(null, "Nablus", 1, 10, VillageSortBy.Name, SortDirection.Asc)).ReturnsAsync(new List<Village>());
        _repository.Setup(x => x.CountAsync(null, "Nablus")).ReturnsAsync(0);

        var result = await Create().GetAllAsync(request);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);

        _repository.Verify(x => x.GetAllAsync(null, "Nablus", 1, 10, VillageSortBy.Name, SortDirection.Asc), Times.Once);
        _repository.Verify(x => x.CountAsync(null, "Nablus"), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_WithSorting_PassesSortingParameters()
    {
        var request = new VillageQueryRequest
        {
            SortBy = VillageSortBy.Name,
            SortDirection = SortDirection.Desc
        };

        _repository.Setup(x => x.GetAllAsync(null, null, 1, 10, VillageSortBy.Name, SortDirection.Desc)).ReturnsAsync(new List<Village>());
        _repository.Setup(x => x.CountAsync(null, null)).ReturnsAsync(0);

        var result = await Create().GetAllAsync(request);

        Assert.Empty(result.Items);

        _repository.Verify(x => x.GetAllAsync(null, null, 1, 10, VillageSortBy.Name, SortDirection.Desc), Times.Once);
        _repository.Verify(x => x.CountAsync(null, null), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_SecondPage_ReturnsCorrectPaginationMetadata()
    {
        var request = new VillageQueryRequest
        {
            Page = 2,
            PageSize = 5
        };

        var villages = new List<Village>
    {
        new Village
        {
            Id = 6,
            Name = "Village Six",
            Slug = "village-six",
            Governorate = "Nablus"
        }
    };

        _repository.Setup(x => x.GetAllAsync(null, null, 2, 5, VillageSortBy.Name, SortDirection.Asc)).ReturnsAsync(villages);
        _repository.Setup(x => x.CountAsync(null, null)).ReturnsAsync(12);

        var result = await Create().GetAllAsync(request);

        Assert.Equal(2, result.Page);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(12, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Single(result.Items);
        Assert.Equal(6, result.Items[0].Id);

        _repository.Verify(x => x.GetAllAsync(null, null, 2, 5, VillageSortBy.Name, SortDirection.Asc), Times.Once);
        _repository.Verify(x => x.CountAsync(null, null), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_RepositoryThrows_PropagatesException()
    {
        var request = new VillageQueryRequest();

        _repository.Setup(x => x.GetAllAsync(request.Search, request.Governorate, request.Page, request.PageSize, request.SortBy, request.SortDirection)).ThrowsAsync(new InvalidOperationException("Database error"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().GetAllAsync(request));

        Assert.Equal("Database error", exception.Message);

        _repository.Verify(x => x.GetAllAsync(request.Search, request.Governorate, request.Page, request.PageSize, request.SortBy, request.SortDirection), Times.Once);
        _repository.Verify(x => x.CountAsync(It.IsAny<string?>(), It.IsAny<string?>()), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByIdAsync_VillageExists_ReturnsVillage()
    {
        int id = 1;

        var createdAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var updatedAt = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc);

        var village = new Village
        {
            Id = id,
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus",
            Description = "A village in Palestine",
            CreatedAtUtc = createdAt,
            UpdatedAtUtc = updatedAt
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(village);

        var result = await Create().GetByIdAsync(id);

        Assert.NotNull(result);
        Assert.Equal(village.Id, result.Id);
        Assert.Equal(village.Name, result.Name);
        Assert.Equal(village.Slug, result.Slug);
        Assert.Equal(village.Governorate, result.Governorate);
        Assert.Equal(village.Description, result.Description);
        Assert.Equal(village.CreatedAtUtc, result.CreatedAtUtc);
        Assert.Equal(village.UpdatedAtUtc, result.UpdatedAtUtc);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByIdAsync_VillageNotFound_ReturnsNull()
    {
        int id = 999;

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((Village?)null);

        var result = await Create().GetByIdAsync(id);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByIdAsync_RepositoryThrows_PropagatesException()
    {
        int id = 1;

        _repository.Setup(x => x.GetByIdAsync(id)).ThrowsAsync(new InvalidOperationException("Database error"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().GetByIdAsync(id));

        Assert.Equal("Database error", exception.Message);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

}
