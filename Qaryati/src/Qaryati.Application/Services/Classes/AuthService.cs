using Qaryati.Application.Auth;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Auth;
using Qaryati.Contracts.DTO.Responses.Auth;

namespace Qaryati.Application.Services.Classes;

public class AuthService : IAuthService
{
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenService _tokenService;

    public AuthService(IIdentityService identityService, IJwtTokenService tokenService)
    {
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        var (succeeded, errors) = await _identityService.CreateUserAsync(request.Email, request.Password);

        if (!succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", errors));
        }
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _identityService.ValidateCredentialsAsync(request.Email, request.Password);
        if (user is null) return null;

        var (token, expiresAt) = _tokenService.Generate(user.Id, user.Email, user.Roles);

        return new AuthResponse { Token = token, ExpiresAt = expiresAt };
    }

    public async Task AssignRoleAsync(Guid userId, string role)
    {
        if (!Enum.TryParse<Role>(role, ignoreCase: true, out var parsed))
        {
            throw new ArgumentException($"Invalid role '{role}'.");
        }

        var (succeeded, errors) = await _identityService.AssignRoleAsync(userId, parsed.ToString());

        if (!succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", errors));
        }
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(Guid userId)
    {
        var roles = await _identityService.GetRolesAsync(userId);
        if (roles is null)
        {
            throw new KeyNotFoundException("User not found.");
        }

        return roles.ToList();
    }

    public async Task<bool> HasRoleAsync(Guid userId, string role)
    {
        if (!Enum.TryParse<Role>(role, ignoreCase: true, out var parsed))
        {
            throw new ArgumentException($"Invalid role '{role}'.");
        }

        var roles = await GetRolesAsync(userId);
        return roles.Contains(parsed.ToString());
    }

    public async Task SetRolesAsync(Guid userId, IEnumerable<string> roles)
    {
        var parsedRoles = new List<string>();

        foreach (var role in roles.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!Enum.TryParse<Role>(role, ignoreCase: true, out var parsed))
            {
                throw new ArgumentException($"Invalid role '{role}'.");
            }

            parsedRoles.Add(parsed.ToString());
        }

        var (succeeded, errors) = await _identityService.SetRolesAsync(userId, parsedRoles);

        if (!succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", errors));
        }
    }

    public async Task RemoveRoleAsync(Guid userId, string role)
    {
        if (!Enum.TryParse<Role>(role, ignoreCase: true, out var parsed))
        {
            throw new ArgumentException($"Invalid role '{role}'.");
        }

        var (succeeded, errors) = await _identityService.RemoveRoleAsync(userId, parsed.ToString());

        if (!succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", errors));
        }
    }
}
