using Qaryati.Contracts.DTO.Requests.Auth;
using Qaryati.Contracts.DTO.Responses.Auth;

namespace Qaryati.Application.Services.Interfaces;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task AssignRoleAsync(Guid userId, string role);
}
