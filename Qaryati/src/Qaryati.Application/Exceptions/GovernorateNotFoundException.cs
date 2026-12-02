namespace Qaryati.Application.Exceptions;

public class GovernorateNotFoundException : Exception
{
    public GovernorateNotFoundException(string governorate) : base($"Governorate '{governorate}' was not found.")
    {
    }
}
