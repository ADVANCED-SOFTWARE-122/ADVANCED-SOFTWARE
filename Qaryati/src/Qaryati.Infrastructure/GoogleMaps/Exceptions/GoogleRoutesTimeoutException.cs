namespace Qaryati.Infrastructure.GoogleMaps.Exceptions;

public class GoogleRoutesTimeoutException : GoogleRoutesException
{
    public GoogleRoutesTimeoutException(Exception innerException) : base("Google Routes API request timed out.", innerException)
    {
    }
}
