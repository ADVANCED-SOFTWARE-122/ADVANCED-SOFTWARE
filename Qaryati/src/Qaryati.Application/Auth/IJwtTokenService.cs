namespace Qaryati.Application.Auth;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) Generate(
        Guid userId, string email, IEnumerable<string> roles);
}
