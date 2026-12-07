namespace Qaryati.Application.Jobs;

public class TransientJobException : Exception
{
    public TransientJobException(string message) : base(message)
    {
    }

    public TransientJobException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
