namespace Qaryati.Contracts.DTO.Responses.Auth;

public class HasRoleResponse
{
    public Guid UserId { get; init; }
    public string Role { get; init; } = string.Empty;
    public bool HasRole { get; init; }
}
