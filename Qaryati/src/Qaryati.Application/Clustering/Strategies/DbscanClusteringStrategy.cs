
using Qaryati.Contracts.DTO.Requests.Clustering;

namespace Qaryati.Application.Clustering.Strategies;

public sealed class DbscanClusteringStrategy : IGeographicClusteringStrategy
{
    public string Key => "dbscan";

    public ClusterResult Cluster(IReadOnlyList<ClusterVillage> villages, ClusterVillagesRequest request, CancellationToken ct)
    {
        var n = villages.Count;
        var visited = new bool[n];
        var labels = Enumerable.Repeat(-1, n).ToArray();
        var groups = new List<ClusterGroup>();
        var neighbors = new List<int>[n];

        List<int> Neighborhood(int index)
        {
            if (neighbors[index] is not null) return neighbors[index];

            var found = new List<int>();
            for (var j = 0; j < n; j++)
            {
                ct.ThrowIfCancellationRequested();
                if (GeoMath.DistanceKm(villages[index].Latitude, villages[index].Longitude,
                    villages[j].Latitude, villages[j].Longitude) <= request.EpsilonKm) found.Add(j);
            }
            return neighbors[index] = found;
        }

        for (var i = 0; i < n; i++)
        {
            ct.ThrowIfCancellationRequested();
            if (visited[i]) continue;

            visited[i] = true;
            var adjacent = Neighborhood(i);
            if (adjacent.Count < request.MinPoints) continue;

            var groupId = groups.Count;
            var members = new List<int> { i };
            var queue = new Queue<int>(adjacent);
            var queued = new HashSet<int>(adjacent);
            labels[i] = groupId;

            while (queue.Count > 0)
            {
                ct.ThrowIfCancellationRequested();
                var point = queue.Dequeue();

                if (!visited[point])
                {
                    visited[point] = true;
                    var pointNeighbors = Neighborhood(point);

                    if (pointNeighbors.Count >= request.MinPoints)
                        foreach (var next in pointNeighbors)
                            if (queued.Add(next)) queue.Enqueue(next);
                }

                if (labels[point] != -1) continue;
                labels[point] = groupId;
                if (point != i) members.Add(point);
            }

            groups.Add(new ClusterGroup(members.Order().ToArray()));
        }

        var noise = Enumerable.Range(0, n).Where(i => labels[i] == -1).ToArray();
        return new ClusterResult(groups, noise, 1);
    }
}
