namespace Qaryati.Contracts.DTO.Responses.Auth;

public class AuthResponse
{
    public string Token { get; init; } = string.Empty;
    public DateTime ExpiresAt { get; init; }
}
