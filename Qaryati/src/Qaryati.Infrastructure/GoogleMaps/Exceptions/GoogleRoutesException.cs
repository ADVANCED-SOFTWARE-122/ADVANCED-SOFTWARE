namespace Qaryati.Infrastructure.GoogleMaps.Exceptions;

public abstract class GoogleRoutesException : Exception
{
    protected GoogleRoutesException(string message) : base(message)
    {
    }

    protected GoogleRoutesException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
