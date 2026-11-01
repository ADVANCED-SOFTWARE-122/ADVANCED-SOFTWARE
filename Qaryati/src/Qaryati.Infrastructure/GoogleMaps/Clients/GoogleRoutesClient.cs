using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using Qaryati.Infrastructure.GoogleMaps.Configuration;
using Qaryati.Infrastructure.GoogleMaps.DTOs.Requests;
using Qaryati.Infrastructure.GoogleMaps.DTOs.Responses;
using Qaryati.Infrastructure.GoogleMaps.Exceptions;

namespace Qaryati.Infrastructure.GoogleMaps.Clients;

public class GoogleRoutesClient : IGoogleRoutesClient
{
    private const string FieldMask = "routes.distanceMeters,routes.duration";

    private readonly HttpClient _httpClient;
    private readonly GoogleMapsOptions _options;

    public GoogleRoutesClient(
        HttpClient httpClient,
        IOptions<GoogleMapsOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<GoogleRouteResponse> ComputeRouteAsync(GoogleRouteRequest request)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException("Google Routes API key is not configured.");
        }

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, _options.RoutesApiUrl);
        httpRequest.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
        httpRequest.Headers.Add("X-Goog-FieldMask", FieldMask);
        httpRequest.Content = JsonContent.Create(request);
        HttpResponseMessage response;

        try
        {
            response = await _httpClient.SendAsync(httpRequest);
        }
        catch (TaskCanceledException ex)
        {
            throw new GoogleRoutesTimeoutException(ex);
        }
        catch (HttpRequestException ex)
        {
            throw new GoogleRoutesUnavailableException(ex);
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new GoogleRoutesApiException(response.StatusCode);
            }

            try
            {
                var result = await response.Content.ReadFromJsonAsync<GoogleRouteResponse>();
                return result ?? throw new GoogleRoutesApiException(HttpStatusCode.BadGateway);
            }
            catch (System.Text.Json.JsonException)
            {
                throw new GoogleRoutesApiException(HttpStatusCode.BadGateway);
            }
        }
    }
}
