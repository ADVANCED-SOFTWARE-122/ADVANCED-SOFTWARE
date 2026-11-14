using System.Globalization;
using Qaryati.Infrastructure.GoogleMaps.Clients;
using Qaryati.Infrastructure.GoogleMaps.DTOs.Requests;
using Qaryati.Infrastructure.GoogleMaps.DTOs.Responses;

namespace Qaryati.TestCommon;

// stand-in for the real google client, each test queues the answer it wants
public class FakeGoogleRoutesClient : IGoogleRoutesClient
{
    private readonly Queue<GoogleRouteResponse> _responses = new();
    private readonly Queue<Exception> _errors = new();

    public GoogleRouteRequest? LastRequest { get; private set; }

    public void Returns(int distanceMeters, double durationSeconds)
    {
        _responses.Enqueue(new GoogleRouteResponse
        {
            Routes =
            [
                new GoogleRoute
                {
                    DistanceMeters = distanceMeters,
                    Duration = durationSeconds.ToString(CultureInfo.InvariantCulture) + "s"
                }
            ]
        });
    }

    public void Throws(Exception error) => _errors.Enqueue(error);

    // an answer with no routes, the mapper treats that as a failure
    public void ReturnsNoRoutes() => _responses.Enqueue(new GoogleRouteResponse());

    public Task<GoogleRouteResponse> ComputeRouteAsync(GoogleRouteRequest request)
    {
        LastRequest = request;

        if (_errors.Count > 0)
        {
            throw _errors.Dequeue();
        }

        if (_responses.Count == 0)
        {
            throw new InvalidOperationException(
                "no fake route was queued, call Returns() or Throws() before hitting the route endpoint");
        }

        return Task.FromResult(_responses.Dequeue());
    }
}
