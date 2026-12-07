
using FluentValidation;
using Qaryati.Application.Geography;
using Qaryati.Contracts.DTO.Requests.Recommendations;
using Qaryati.Contracts.DTO.Responses.Recommendations;

namespace Qaryati.Application.Recommendations;

public sealed class VillageRecommendationService(
    IVillageRecommendationRepository repository,
    IValidator<VillageRecommendationRequest> validator) : IVillageRecommendationService
{
    public async Task<List<VillageRecommendationResponse>> RecommendAsync(
        int villageId, VillageRecommendationRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var villages = await repository.GetSnapshotsAsync(cancellationToken);
        var origin = villages.FirstOrDefault(x => x.Id == villageId) ?? throw new RecommendationVillageNotFoundException(villageId);
        var output = new List<VillageRecommendationResponse>();
        foreach (var candidate in villages)
        {
            if (candidate.Id == villageId) continue;
            var distance = MinimumDistance(origin.Locations, candidate.Locations);
            if (distance.HasValue && distance.Value > request.MaxDistanceKm) continue;
            double sum = 0, effectiveWeight = 0;
            var evidence = 0;
            var reasons = new List<string>();
            double? geo = null;
            double? pop = null;
            double? agri = null;
            double? heritage = null;
            if (request.GeographicWeight > 0 && distance.HasValue)
            {
                geo = Math.Max(0, 1 - distance.Value / request.MaxDistanceKm);
                sum += request.GeographicWeight * geo.Value;
                effectiveWeight += request.GeographicWeight;
                evidence++;
                if (distance.Value <= 10)
                    reasons.Add("Nearby village");
            }

            if (request.PopulationWeight > 0 &&
                origin.LatestPopulation.HasValue &&
                candidate.LatestPopulation.HasValue)
            {
                var a = origin.LatestPopulation.Value;
                var b = candidate.LatestPopulation.Value;
                pop = a == 0 && b == 0 ? 1 : Math.Min(a, b) / (double)Math.Max(a, b);
                sum += request.PopulationWeight * pop.Value;
                effectiveWeight += request.PopulationWeight;
                evidence++;

                if (pop >= 0.8)
                    reasons.Add("Similar population");
            }

            if (request.AgricultureWeight > 0 &&
                origin.AgriculturalActivities.Count > 0 &&
                candidate.AgriculturalActivities.Count > 0)
            {
                agri = Jaccard(origin.AgriculturalActivities.Select(Normalize), candidate.AgriculturalActivities.Select(Normalize));
                sum += request.AgricultureWeight * agri.Value;
                effectiveWeight += request.AgricultureWeight;
                evidence++;
                if (agri > 0) reasons.Add("Shared agricultural activities");
            }

            if (request.HeritageWeight > 0 && origin.HeritageTypes.Count > 0 && candidate.HeritageTypes.Count > 0)
            {
                heritage = Jaccard(origin.HeritageTypes, candidate.HeritageTypes);
                sum += request.HeritageWeight * heritage.Value;
                effectiveWeight += request.HeritageWeight;
                evidence++;
                if (heritage > 0) reasons.Add("Similar heritage site types");
            }

            if (effectiveWeight == 0) continue;

            output.Add(new VillageRecommendationResponse
            {
                VillageId = candidate.Id,
                Name = candidate.Name,
                Governorate = candidate.Governorate,
                Score = Math.Round(100 * sum / effectiveWeight, 2),
                DistanceKm = distance.HasValue ? Math.Round(distance.Value, 2) : null,
                GeographicSimilarity = Round(geo),
                PopulationSimilarity = Round(pop),
                AgricultureSimilarity = Round(agri),
                HeritageSimilarity = Round(heritage),
                EvidenceCount = evidence,
                Reasons = reasons
            });
        }

        return output
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.EvidenceCount)
            .ThenBy(x => x.DistanceKm ?? double.PositiveInfinity)
            .ThenBy(x => x.VillageId)
            .Take(request.Limit)
            .ToList();
    }

    private static double? Round(double? value) =>
        value.HasValue ? Math.Round(value.Value, 4) : null;

    private static string Normalize(string value) => string.Join(" ", value.Trim().ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static double Jaccard<T>(IEnumerable<T> a, IEnumerable<T> b)
    {
        var left = a.ToHashSet();
        var right = b.ToHashSet();
        var union = left.Union(right).Count();
        return union == 0 ? 0 : left.Intersect(right).Count() / (double)union;
    }

    private static double? MinimumDistance(
        IReadOnlyList<VillageCoordinate> origin,
        IReadOnlyList<VillageCoordinate> other)
    {
        if (origin.Count == 0 || other.Count == 0) return null;

        double min = double.PositiveInfinity;
        foreach (var a in origin)
        {
            foreach (var b in other)
            {
                min = Math.Min(min, GeoDistance.HaversineKm(a.Latitude, a.Longitude, b.Latitude, b.Longitude));
            }
        }
        return min;
    }
}
