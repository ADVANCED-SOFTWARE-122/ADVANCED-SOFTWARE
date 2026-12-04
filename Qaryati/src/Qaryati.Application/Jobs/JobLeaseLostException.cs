namespace Qaryati.Application.Jobs;

public class JobLeaseLostException : Exception
{
    public JobLeaseLostException() : base("The worker no longer owns the job lease.")
    {
    }
}
