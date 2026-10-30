using Qaryati.Contracts.DTO.Requests.Auth;
using Qaryati.Contracts.DTO.Responses.Auth;

namespace Qaryati.Application.Services.Interfaces;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task AssignRoleAsync(Guid userId, string role);
    Task<IReadOnlyList<string>> GetRolesAsync(Guid userId);
    Task<bool> HasRoleAsync(Guid userId, string role);
    Task SetRolesAsync(Guid userId, IEnumerable<string> roles);
    Task RemoveRoleAsync(Guid userId, string role);
}
