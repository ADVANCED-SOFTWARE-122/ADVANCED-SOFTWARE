using System.Net;

namespace Qaryati.Infrastructure.GoogleMaps.Exceptions;

public class GoogleRoutesApiException : GoogleRoutesException
{
    public HttpStatusCode StatusCode { get; }

    public GoogleRoutesApiException(HttpStatusCode statusCode) : base($"Google Routes API returned HTTP {(int)statusCode}.")
    {
        StatusCode = statusCode;
    }
}
