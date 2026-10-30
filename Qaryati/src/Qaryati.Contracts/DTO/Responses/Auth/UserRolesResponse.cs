namespace Qaryati.Contracts.DTO.Responses.Auth;

public class UserRolesResponse
{
    public Guid UserId { get; init; }
    public IReadOnlyList<string> Roles { get; init; } = Array.Empty<string>();
}
