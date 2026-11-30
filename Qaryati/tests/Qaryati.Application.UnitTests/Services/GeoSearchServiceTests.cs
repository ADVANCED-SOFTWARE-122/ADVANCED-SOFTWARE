
using FluentValidation;
using Qaryati.Application.Geography;
using Qaryati.Application.Validation;
using Qaryati.Contracts.DTO.Requests.Geography;

namespace Qaryati.Application.UnitTests.Services;

public class GeoSearchServiceTests
{
    private sealed class StubRepository(List<GeoSearchCandidate> candidates) : IGeoSearchRepository
    {
        public Task<List<GeoSearchCandidate>> FindCandidatesAsync(
            double minLat,
            double maxLat,
            double minLon,
            double maxLon,
            bool crossesDateline,
            bool allLongitudes,
            double? minElevation,
            double? maxElevation,
            string? governorate,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(candidates
                .Where(c =>
                    c.Latitude >= minLat &&
                    c.Latitude <= maxLat &&
                    (allLongitudes ||
                        (crossesDateline
                            ? c.Longitude >= minLon || c.Longitude <= maxLon
                            : c.Longitude >= minLon && c.Longitude <= maxLon)) &&
                    (!minElevation.HasValue || c.Elevation >= minElevation) &&
                    (!maxElevation.HasValue || c.Elevation <= maxElevation) &&
                    (string.IsNullOrWhiteSpace(governorate) || c.Governorate == governorate))
                .ToList());
        }
    }

    [Fact]
    public async Task Search_ExcludesDistantVillagesAndDeduplicatesLocations()
    {
        var service = new GeoSearchService(new StubRepository([
            new(1, "One", "Nablus", 32.2211, 35.2544, 500),
            new(1, "One", "Nablus", 32.2200, 35.2500, 510),
            new(2, "Two", "Nablus", 33.0000, 35.0000, 400)
        ]), new GeoSearchVillagesValidator());

        var result = await service.SearchAsync(new GeoSearchVillagesRequest
        {
            Latitude = 32.2211,
            Longitude = 35.2544,
            RadiusKm = 5
        });

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal(1, result.Items[0].VillageId);
        Assert.Equal(0, result.Items[0].DistanceKm);
    }

    [Fact]
    public async Task Search_PaginatesAfterDistanceSorting()
    {
        var service = new GeoSearchService(new StubRepository([
            new(1, "First", "Nablus", 32.2211, 35.2544, 500),
            new(2, "Second", "Nablus", 32.2300, 35.2544, 500)
        ]), new GeoSearchVillagesValidator());

        var result = await service.SearchAsync(new GeoSearchVillagesRequest
        {
            Latitude = 32.2211,
            Longitude = 35.2544,
            RadiusKm = 10,
            Page = 2,
            PageSize = 1
        });

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(2, result.Items.Single().VillageId);
    }

    [Fact]
    public async Task Search_RejectsInvalidCoordinates()
    {
        var service = new GeoSearchService(new StubRepository([]), new GeoSearchVillagesValidator());

        await Assert.ThrowsAsync<ValidationException>(() =>
            service.SearchAsync(new GeoSearchVillagesRequest
            {
                Latitude = 91,
                Longitude = 35,
                RadiusKm = 10
            }));
    }

    [Fact]
    public void BoundingBox_SupportsInternationalDateLine()
    {
        var box = GeoDistance.BoundingBox(0, 179.9, 50);

        Assert.True(box.CrossesDateline);
        Assert.False(box.AllLongitudes);
    }

    [Fact]
    public void Haversine_ZeroDistanceIsZero()
    {
        Assert.Equal(0, GeoDistance.HaversineKm(32, 35, 32, 35), 8);
    }
}
