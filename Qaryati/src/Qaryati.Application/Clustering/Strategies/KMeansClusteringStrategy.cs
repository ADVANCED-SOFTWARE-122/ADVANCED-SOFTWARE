
using Qaryati.Contracts.DTO.Requests.Clustering;

namespace Qaryati.Application.Clustering.Strategies;

public sealed class KMeansClusteringStrategy : IGeographicClusteringStrategy
{
    public string Key => "kmeans";

    public ClusterResult Cluster(IReadOnlyList<ClusterVillage> villages, ClusterVillagesRequest request, CancellationToken ct)
    {
        var n = villages.Count;
        if (n == 0) return new ClusterResult([], [], 0);
        if (request.K > n) throw new ArgumentException("K must not exceed the number of villages.");

        var centers = new List<(double Latitude, double Longitude)> { (villages[0].Latitude, villages[0].Longitude) };
        var chosen = new HashSet<int> { 0 };

        for (var c = 1; c < request.K; c++)
        {
            ct.ThrowIfCancellationRequested();
            var bestIndex = -1;
            var maxDistance = double.NegativeInfinity;

            for (var i = 0; i < n; i++)
            {
                if (chosen.Contains(i)) continue;

                var distance = centers.Min(center => GeoMath.DistanceKm(
                    villages[i].Latitude, villages[i].Longitude, center.Latitude, center.Longitude));

                if (distance <= maxDistance) continue;
                maxDistance = distance;
                bestIndex = i;
            }

            chosen.Add(bestIndex);
            centers.Add((villages[bestIndex].Latitude, villages[bestIndex].Longitude));
        }

        var labels = Enumerable.Repeat(-1, n).ToArray();
        var iterations = 0;

        for (var iteration = 0; iteration < request.MaxIterations; iteration++)
        {
            ct.ThrowIfCancellationRequested();
            iterations++;
            var changed = false;

            for (var i = 0; i < n; i++)
            {
                var nearest = 0;
                var min = double.PositiveInfinity;

                for (var c = 0; c < centers.Count; c++)
                {
                    var distance = GeoMath.DistanceKm(villages[i].Latitude, villages[i].Longitude,
                        centers[c].Latitude, centers[c].Longitude);

                    if (distance >= min) continue;
                    min = distance;
                    nearest = c;
                }

                if (labels[i] == nearest) continue;
                labels[i] = nearest;
                changed = true;
            }

            var counts = Enumerable.Range(0, request.K).Select(c => labels.Count(x => x == c)).ToArray();

            for (var c = 0; c < request.K; c++)
            {
                if (counts[c] > 0) continue;

                var donorIndex = -1;
                var farthest = double.NegativeInfinity;

                for (var i = 0; i < n; i++)
                {
                    var assigned = labels[i];
                    if (counts[assigned] <= 1) continue;

                    var distance = GeoMath.DistanceKm(villages[i].Latitude, villages[i].Longitude,
                        centers[assigned].Latitude, centers[assigned].Longitude);

                    if (distance <= farthest) continue;
                    farthest = distance;
                    donorIndex = i;
                }

                if (donorIndex < 0) throw new InvalidOperationException("Cannot repair an empty cluster.");

                counts[labels[donorIndex]]--;
                labels[donorIndex] = c;
                counts[c]++;
                changed = true;
            }

            for (var c = 0; c < request.K; c++)
                centers[c] = GeoMath.Centroid(Enumerable.Range(0, n).Where(i => labels[i] == c)
                    .Select(i => (villages[i].Latitude, villages[i].Longitude)));

            if (!changed) break;
        }

        var groups = Enumerable.Range(0, request.K)
            .Select(c => new ClusterGroup(Enumerable.Range(0, n).Where(i => labels[i] == c).ToArray()))
            .ToArray();

        return new ClusterResult(groups, [], iterations);
    }
}
