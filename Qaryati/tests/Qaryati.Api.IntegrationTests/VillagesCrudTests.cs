using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Qaryati.Api.Controllers.Villages;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Villages;
using Qaryati.Contracts.DTO.Responses.Common;
using Qaryati.Contracts.DTO.Responses.Villages;
using Qaryati.Contracts.Enums.Villages;

namespace Qaryati.Api.IntegrationTests;

public class VillagesCrudTests
{
    private readonly Mock<IVillageService> _service = new();

    private VillagesController CreateController() => new(_service.Object);

    private static VillageResponse Village(int id = 1, string name = "Village", string? governorate = "Irbid") => new()
    {
        Id = id,
        Name = name,
        Slug = $"village-{id}",
        Governorate = governorate ?? "Irbid",
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow
    };

    [Fact]
    public async Task List_IsPublic_AndReturnsPage()
    {
        var request = new VillageQueryRequest();
        _service.Setup(s => s.GetAllAsync(request)).ReturnsAsync(new PagedResponse<VillageResponse>
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 0
        });

        var result = await CreateController().GetAll(request);

        var body = Assert.IsType<PagedResponse<VillageResponse>>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Empty(body.Items);
        Assert.Equal(1, body.Page);
        Assert.Equal(10, body.PageSize);
        Assert.Equal(0, body.TotalCount);
        _service.Verify(s => s.GetAllAsync(request), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(nameof(VillagesController.Create), "Admin,Editor")]
    [InlineData(nameof(VillagesController.Delete), "Admin")]
    public void WriteEndpoints_RequireTheExpectedRoles(string actionName, string expectedRoles)
    {
        var method = typeof(VillagesController).GetMethod(actionName);
        var authorize = method!.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(authorize);
        Assert.Equal(expectedRoles, authorize!.Roles);
    }

    [Fact]
    public async Task Create_AsEditor_Returns201AndRoundTrips()
    {
        var request = new CreateVillageRequest
        {
            Name = "Created Village",
            Slug = "crud-create",
            Governorate = "Ajloun",
            Description = "test"
        };
        var created = new VillageResponse
        {
            Id = 7,
            Name = request.Name,
            Slug = request.Slug,
            Governorate = request.Governorate,
            Description = request.Description,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        _service.Setup(s => s.CreateAsync(request)).ReturnsAsync(created);

        var result = await CreateController().Create(request);

        var response = Assert.IsType<CreatedAtActionResult>(result);
        var body = Assert.IsType<VillageResponse>(response.Value);
        Assert.Equal("Created Village", body.Name);
        Assert.Equal("crud-create", body.Slug);
        Assert.Equal("Ajloun", body.Governorate);
        Assert.True(body.CreatedAtUtc > DateTime.UtcNow.AddMinutes(-5));
        Assert.Equal(7, Convert.ToInt32(response.RouteValues!["id"]));
        _service.Verify(s => s.CreateAsync(request), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_DuplicateSlug_PropagatesServiceError()
    {
        var request = new CreateVillageRequest
        {
            Name = "Second One",
            Slug = "duplicate",
            Governorate = "Irbid"
        };
        _service.Setup(s => s.CreateAsync(request))
            .ThrowsAsync(new InvalidOperationException("A village with slug 'duplicate' already exists."));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateController().Create(request));

        Assert.Equal("A village with slug 'duplicate' already exists.", error.Message);
        _service.Verify(s => s.CreateAsync(request), Times.Once);
    }

    [Fact]
    public async Task GetById_UnknownVillage_Returns404()
    {
        _service.Setup(s => s.GetByIdAsync(123456)).ReturnsAsync((VillageResponse?)null);

        var result = await CreateController().GetById(123456);

        Assert.IsType<NotFoundResult>(result);
        _service.Verify(s => s.GetByIdAsync(123456), Times.Once);
    }

    [Fact]
    public async Task GetById_ReturnsTheVillage()
    {
        var village = Village();
        _service.Setup(s => s.GetByIdAsync(village.Id)).ReturnsAsync(village);

        var result = await CreateController().GetById(village.Id);

        var body = Assert.IsType<VillageResponse>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal(village.Id, body.Id);
        Assert.Equal(village.Slug, body.Slug);
        _service.Verify(s => s.GetByIdAsync(village.Id), Times.Once);
    }

    [Fact]
    public async Task Delete_AsAdmin_RemovesTheVillage()
    {
        _service.Setup(s => s.DeleteAsync(3)).ReturnsAsync(true);

        var result = await CreateController().Delete(3);

        Assert.IsType<NoContentResult>(result);
        _service.Verify(s => s.DeleteAsync(3), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Delete_UnknownVillage_Returns404()
    {
        _service.Setup(s => s.DeleteAsync(987654)).ReturnsAsync(false);

        var result = await CreateController().Delete(987654);

        Assert.IsType<NotFoundResult>(result);
        _service.Verify(s => s.DeleteAsync(987654), Times.Once);
    }

    [Fact]
    public async Task Delete_CascadesToNamesAndLocations_ThroughTheService()
    {
        _service.Setup(s => s.DeleteAsync(5)).ReturnsAsync(true);

        var result = await CreateController().Delete(5);

        Assert.IsType<NoContentResult>(result);
        _service.Verify(s => s.DeleteAsync(5), Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task List_PaginatesAndCounts()
    {
        var request = new VillageQueryRequest { Page = 2, PageSize = 2 };
        var page = new PagedResponse<VillageResponse>
        {
            Items = [Village(3)],
            Page = 2,
            PageSize = 2,
            TotalCount = 3,
            TotalPages = 2
        };
        _service.Setup(s => s.GetAllAsync(request)).ReturnsAsync(page);

        var result = await CreateController().GetAll(request);

        var body = Assert.IsType<PagedResponse<VillageResponse>>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Single(body.Items);
        Assert.Equal(3, body.TotalCount);
        Assert.Equal(2, body.TotalPages);
        _service.Verify(s => s.GetAllAsync(request), Times.Once);
    }

    [Fact]
    public async Task List_SortByNameDescending_AndSearch_ArePassedToTheService()
    {
        var request = new VillageQueryRequest
        {
            Search = "Yuba",
            SortBy = VillageSortBy.Name,
            SortDirection = SortDirection.Desc
        };
        var page = new PagedResponse<VillageResponse>
        {
            Items = [Village(1, "Zzz Village"), Village(2, "Aaa Village")]
        };
        _service.Setup(s => s.GetAllAsync(request)).ReturnsAsync(page);

        var result = await CreateController().GetAll(request);

        var body = Assert.IsType<PagedResponse<VillageResponse>>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal("Zzz Village", body.Items[0].Name);
        Assert.Equal("Aaa Village", body.Items[1].Name);
        _service.Verify(s => s.GetAllAsync(request), Times.Once);
    }

    [Fact]
    public async Task List_FiltersByGovernorate()
    {
        var request = new VillageQueryRequest { Governorate = "Madaba" };
        _service.Setup(s => s.GetAllAsync(request)).ReturnsAsync(new PagedResponse<VillageResponse>
        {
            Items = [Village(1, "Madaba Town", "Madaba")]
        });

        var result = await CreateController().GetAll(request);

        var body = Assert.IsType<PagedResponse<VillageResponse>>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Single(body.Items);
        Assert.All(body.Items, v => Assert.Equal("Madaba", v.Governorate));
        _service.Verify(s => s.GetAllAsync(request), Times.Once);
    }

    [Fact]
    public async Task List_InvalidPage_PropagatesValidationError()
    {
        var request = new VillageQueryRequest { Page = 0 };
        _service.Setup(s => s.GetAllAsync(request))
            .ThrowsAsync(new ArgumentException("Page must be greater than zero."));

        var error = await Assert.ThrowsAsync<ArgumentException>(
            () => CreateController().GetAll(request));

        Assert.Equal("Page must be greater than zero.", error.Message);
        _service.Verify(s => s.GetAllAsync(request), Times.Once);
    }
}
