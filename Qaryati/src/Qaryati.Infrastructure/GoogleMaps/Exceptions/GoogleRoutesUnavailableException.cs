namespace Qaryati.Infrastructure.GoogleMaps.Exceptions;

public class GoogleRoutesUnavailableException : GoogleRoutesException
{
    public GoogleRoutesUnavailableException(Exception innerException) : base("Google Routes API is currently unavailable.", innerException)
    {
    }
}
