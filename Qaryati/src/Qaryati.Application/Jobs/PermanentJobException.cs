namespace Qaryati.Application.Jobs;

public class PermanentJobException : Exception
{
    public PermanentJobException(string message) : base(message)
    {
    }

    public PermanentJobException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
