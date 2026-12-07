namespace Qaryati.Application.Jobs;

public class JobNotFoundException : Exception
{
    public JobNotFoundException() : base("The requested job was not found.")
    {
    }
}
