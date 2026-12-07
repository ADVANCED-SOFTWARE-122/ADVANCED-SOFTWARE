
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


    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsCreatedVillage()
    {
        var request = new CreateVillageRequest
        {
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus",
            Description = "A village in Palestine"
        };

        Village? addedVillage = null;

        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ReturnsAsync(false);
        _repository.Setup(x => x.AddAsync(It.IsAny<Village>())).Callback<Village>(x => addedVillage = x).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().CreateAsync(request);

        Assert.NotNull(addedVillage);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Slug, result.Slug);
        Assert.Equal(request.Governorate, result.Governorate);
        Assert.Equal(request.Description, result.Description);
        Assert.Equal(addedVillage.Id, result.Id);
        Assert.Equal(addedVillage.CreatedAtUtc, result.CreatedAtUtc);
        Assert.Equal(addedVillage.UpdatedAtUtc, result.UpdatedAtUtc);

        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.AddAsync(It.Is<Village>(v => v.Name == request.Name && v.Slug == request.Slug && v.Governorate == request.Governorate && v.Description == request.Description)), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_SlugAlreadyExists_ThrowsException()
    {
        var request = new CreateVillageRequest
        {
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus"
        };

        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().CreateAsync(request));

        Assert.Equal("A village with slug 'nablus' already exists.", exception.Message);

        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.AddAsync(It.IsAny<Village>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_NullDescription_CreatesSuccessfully()
    {
        var request = new CreateVillageRequest
        {
            Name = "Asira",
            Slug = "asira",
            Governorate = "Nablus",
            Description = null
        };

        Village? addedVillage = null;

        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ReturnsAsync(false);
        _repository.Setup(x => x.AddAsync(It.IsAny<Village>())).Callback<Village>(x => addedVillage = x).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().CreateAsync(request);

        Assert.NotNull(addedVillage);
        Assert.Null(addedVillage.Description);
        Assert.Null(result.Description);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Slug, result.Slug);
        Assert.Equal(request.Governorate, result.Governorate);

        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.AddAsync(It.IsAny<Village>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_SetsTimestampsCorrectly()
    {
        var request = new CreateVillageRequest
        {
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus"
        };

        Village? addedVillage = null;
        var before = DateTime.UtcNow;

        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ReturnsAsync(false);
        _repository.Setup(x => x.AddAsync(It.IsAny<Village>())).Callback<Village>(x => addedVillage = x).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().CreateAsync(request);

        var after = DateTime.UtcNow;

        Assert.NotNull(addedVillage);
        Assert.InRange(result.CreatedAtUtc, before, after);
        Assert.Equal(result.CreatedAtUtc, result.UpdatedAtUtc);
        Assert.Equal(DateTimeKind.Utc, result.CreatedAtUtc.Kind);
        Assert.Equal(addedVillage.CreatedAtUtc, result.CreatedAtUtc);
        Assert.Equal(addedVillage.UpdatedAtUtc, result.UpdatedAtUtc);

        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.AddAsync(It.IsAny<Village>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CallsAddAndSaveInOrder()
    {
        var request = new CreateVillageRequest
        {
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus"
        };

        var callOrder = new List<string>();

        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).Callback(() => callOrder.Add("SlugCheck")).ReturnsAsync(false);
        _repository.Setup(x => x.AddAsync(It.IsAny<Village>())).Callback(() => callOrder.Add("Add")).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).Callback(() => callOrder.Add("Save")).Returns(Task.CompletedTask);

        await Create().CreateAsync(request);

        Assert.Equal(new[] { "SlugCheck", "Add", "Save" }, callOrder);

        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.AddAsync(It.IsAny<Village>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_AddThrows_PropagatesException()
    {
        var request = new CreateVillageRequest
        {
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus"
        };

        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ReturnsAsync(false);
        _repository.Setup(x => x.AddAsync(It.IsAny<Village>())).ThrowsAsync(new InvalidOperationException("Add failed"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().CreateAsync(request));

        Assert.Equal("Add failed", exception.Message);

        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.AddAsync(It.IsAny<Village>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_SaveChangesThrows_PropagatesException()
    {
        var request = new CreateVillageRequest
        {
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus"
        };

        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ReturnsAsync(false);
        _repository.Setup(x => x.AddAsync(It.IsAny<Village>())).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).ThrowsAsync(new InvalidOperationException("Save failed"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().CreateAsync(request));

        Assert.Equal("Save failed", exception.Message);

        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.AddAsync(It.IsAny<Village>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_SlugCheckThrows_PropagatesException()
    {
        var request = new CreateVillageRequest
        {
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus"
        };

        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ThrowsAsync(new InvalidOperationException("Slug check failed"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().CreateAsync(request));

        Assert.Equal("Slug check failed", exception.Message);

        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.AddAsync(It.IsAny<Village>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_VillageExists_UpdatesSuccessfully()
    {
        int id = 1;

        var village = new Village
        {
            Id = id,
            Name = "Old Name",
            Slug = "old-name",
            Governorate = "Nablus",
            Description = "Old description"
        };

        var request = new UpdateVillageRequest
        {
            Name = "New Name",
            Slug = "new-name",
            Governorate = "Ramallah",
            Description = "New description"
        };

        _repository.Setup(x => x.GetByIdForUpdateAsync(id)).ReturnsAsync(village);
        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ReturnsAsync(false);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().UpdateAsync(id, request);

        Assert.NotNull(result);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Slug, result.Slug);
        Assert.Equal(request.Governorate, result.Governorate);
        Assert.Equal(request.Description, result.Description);
        Assert.Equal(request.Name, village.Name);
        Assert.Equal(request.Slug, village.Slug);
        Assert.Equal(request.Governorate, village.Governorate);
        Assert.Equal(request.Description, village.Description);

        _repository.Verify(x => x.GetByIdForUpdateAsync(id), Times.Once);
        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_VillageNotFound_ReturnsNull()
    {
        int id = 999;

        var request = new UpdateVillageRequest
        {
            Name = "New Name",
            Slug = "new-name",
            Governorate = "Nablus"
        };

        _repository.Setup(x => x.GetByIdForUpdateAsync(id)).ReturnsAsync((Village?)null);

        var result = await Create().UpdateAsync(id, request);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdForUpdateAsync(id), Times.Once);
        _repository.Verify(x => x.SlugExistsAsync(It.IsAny<string>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_SameSlug_SkipsSlugCheck()
    {
        int id = 1;

        var village = new Village
        {
            Id = id,
            Name = "Old Name",
            Slug = "nablus",
            Governorate = "Nablus"
        };

        var request = new UpdateVillageRequest
        {
            Name = "Updated Name",
            Slug = "nablus",
            Governorate = "Nablus"
        };

        _repository.Setup(x => x.GetByIdForUpdateAsync(id)).ReturnsAsync(village);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().UpdateAsync(id, request);

        Assert.NotNull(result);
        Assert.Equal("nablus", result.Slug);
        Assert.Equal("Updated Name", result.Name);

        _repository.Verify(x => x.GetByIdForUpdateAsync(id), Times.Once);
        _repository.Verify(x => x.SlugExistsAsync(It.IsAny<string>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_NewSlugAvailable_UpdatesSuccessfully()
    {
        int id = 1;

        var village = new Village
        {
            Id = id,
            Name = "Nablus",
            Slug = "old-slug",
            Governorate = "Nablus"
        };

        var request = new UpdateVillageRequest
        {
            Name = "Nablus",
            Slug = "new-slug",
            Governorate = "Nablus"
        };

        _repository.Setup(x => x.GetByIdForUpdateAsync(id)).ReturnsAsync(village);
        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ReturnsAsync(false);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().UpdateAsync(id, request);

        Assert.NotNull(result);
        Assert.Equal("new-slug", result.Slug);
        Assert.Equal("new-slug", village.Slug);

        _repository.Verify(x => x.GetByIdForUpdateAsync(id), Times.Once);
        _repository.Verify(x => x.SlugExistsAsync("new-slug"), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_DuplicateSlug_ThrowsException()
    {
        int id = 1;

        var village = new Village
        {
            Id = id,
            Name = "Old Name",
            Slug = "old-slug",
            Governorate = "Nablus"
        };

        var request = new UpdateVillageRequest
        {
            Name = "New Name",
            Slug = "existing-slug",
            Governorate = "Ramallah"
        };

        _repository.Setup(x => x.GetByIdForUpdateAsync(id)).ReturnsAsync(village);
        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().UpdateAsync(id, request));

        Assert.Equal("A village with slug 'existing-slug' already exists.", exception.Message);
        Assert.Equal("Old Name", village.Name);
        Assert.Equal("old-slug", village.Slug);
        Assert.Equal("Nablus", village.Governorate);

        _repository.Verify(x => x.GetByIdForUpdateAsync(id), Times.Once);
        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_NullDescription_UpdatesSuccessfully()
    {
        int id = 1;

        var village = new Village
        {
            Id = id,
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus",
            Description = "Old description"
        };

        var request = new UpdateVillageRequest
        {
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus",
            Description = null
        };

        _repository.Setup(x => x.GetByIdForUpdateAsync(id)).ReturnsAsync(village);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().UpdateAsync(id, request);

        Assert.NotNull(result);
        Assert.Null(result.Description);
        Assert.Null(village.Description);

        _repository.Verify(x => x.GetByIdForUpdateAsync(id), Times.Once);
        _repository.Verify(x => x.SlugExistsAsync(It.IsAny<string>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesTimestamp()
    {
        int id = 1;
        var createdAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var oldUpdatedAt = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc);

        var village = new Village
        {
            Id = id,
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus",
            CreatedAtUtc = createdAt,
            UpdatedAtUtc = oldUpdatedAt
        };

        var request = new UpdateVillageRequest
        {
            Name = "Updated Nablus",
            Slug = "nablus",
            Governorate = "Nablus"
        };

        _repository.Setup(x => x.GetByIdForUpdateAsync(id)).ReturnsAsync(village);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var before = DateTime.UtcNow;

        var result = await Create().UpdateAsync(id, request);

        var after = DateTime.UtcNow;

        Assert.NotNull(result);
        Assert.Equal(createdAt, result.CreatedAtUtc);
        Assert.Equal(createdAt, village.CreatedAtUtc);
        Assert.InRange(result.UpdatedAtUtc, before, after);
        Assert.True(result.UpdatedAtUtc > oldUpdatedAt);
        Assert.Equal(DateTimeKind.Utc, result.UpdatedAtUtc.Kind);
        Assert.Equal(village.UpdatedAtUtc, result.UpdatedAtUtc);

        _repository.Verify(x => x.GetByIdForUpdateAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_PreservesId()
    {
        int id = 1;

        var village = new Village
        {
            Id = id,
            Name = "Old Name",
            Slug = "old-slug",
            Governorate = "Nablus"
        };

        var request = new UpdateVillageRequest
        {
            Name = "New Name",
            Slug = "old-slug",
            Governorate = "Ramallah"
        };

        _repository.Setup(x => x.GetByIdForUpdateAsync(id)).ReturnsAsync(village);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().UpdateAsync(id, request);

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal(id, village.Id);

        _repository.Verify(x => x.GetByIdForUpdateAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_GetByIdThrows_PropagatesException()
    {
        int id = 1;

        var request = new UpdateVillageRequest
        {
            Name = "New Name",
            Slug = "new-slug",
            Governorate = "Nablus"
        };

        _repository.Setup(x => x.GetByIdForUpdateAsync(id)).ThrowsAsync(new InvalidOperationException("Database error"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().UpdateAsync(id, request));

        Assert.Equal("Database error", exception.Message);

        _repository.Verify(x => x.GetByIdForUpdateAsync(id), Times.Once);
        _repository.Verify(x => x.SlugExistsAsync(It.IsAny<string>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_SlugCheckThrows_PropagatesException()
    {
        int id = 1;

        var village = new Village
        {
            Id = id,
            Name = "Old Name",
            Slug = "old-slug",
            Governorate = "Nablus"
        };

        var request = new UpdateVillageRequest
        {
            Name = "New Name",
            Slug = "new-slug",
            Governorate = "Ramallah"
        };

        _repository.Setup(x => x.GetByIdForUpdateAsync(id)).ReturnsAsync(village);
        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ThrowsAsync(new InvalidOperationException("Slug check failed"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().UpdateAsync(id, request));

        Assert.Equal("Slug check failed", exception.Message);
        Assert.Equal("Old Name", village.Name);
        Assert.Equal("old-slug", village.Slug);

        _repository.Verify(x => x.GetByIdForUpdateAsync(id), Times.Once);
        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_SaveChangesThrows_PropagatesException()
    {
        int id = 1;

        var village = new Village
        {
            Id = id,
            Name = "Old Name",
            Slug = "old-slug",
            Governorate = "Nablus"
        };

        var request = new UpdateVillageRequest
        {
            Name = "New Name",
            Slug = "new-slug",
            Governorate = "Ramallah"
        };

        _repository.Setup(x => x.GetByIdForUpdateAsync(id)).ReturnsAsync(village);
        _repository.Setup(x => x.SlugExistsAsync(request.Slug)).ReturnsAsync(false);
        _repository.Setup(x => x.SaveChangesAsync()).ThrowsAsync(new InvalidOperationException("Save failed"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().UpdateAsync(id, request));

        Assert.Equal("Save failed", exception.Message);

        _repository.Verify(x => x.GetByIdForUpdateAsync(id), Times.Once);
        _repository.Verify(x => x.SlugExistsAsync(request.Slug), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_VillageExists_ReturnsTrue()
    {
        int id = 1;

        _repository.Setup(x => x.DeleteAsync(id)).ReturnsAsync(true);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().DeleteAsync(id);

        Assert.True(result);

        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_VillageNotFound_ReturnsFalse()
    {
        int id = 999;

        _repository.Setup(x => x.DeleteAsync(id)).ReturnsAsync(false);

        var result = await Create().DeleteAsync(id);

        Assert.False(result);

        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_DeleteThrows_PropagatesException()
    {
        int id = 1;

        _repository.Setup(x => x.DeleteAsync(id)).ThrowsAsync(new InvalidOperationException("Delete failed"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().DeleteAsync(id));

        Assert.Equal("Delete failed", exception.Message);

        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_SaveChangesThrows_PropagatesException()
    {
        int id = 1;

        _repository.Setup(x => x.DeleteAsync(id)).ReturnsAsync(true);
        _repository.Setup(x => x.SaveChangesAsync()).ThrowsAsync(new InvalidOperationException("Save failed"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => Create().DeleteAsync(id));

        Assert.Equal("Save failed", exception.Message);

        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_ValidId_CallsDeleteBeforeSave()
    {
        int id = 1;
        var callOrder = new List<string>();

        _repository.Setup(x => x.DeleteAsync(id)).Callback(() => callOrder.Add("Delete")).ReturnsAsync(true);
        _repository.Setup(x => x.SaveChangesAsync()).Callback(() => callOrder.Add("Save")).Returns(Task.CompletedTask);

        var result = await Create().DeleteAsync(id);

        Assert.True(result);
        Assert.Equal(new[] { "Delete", "Save" }, callOrder);

        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
    }


}
