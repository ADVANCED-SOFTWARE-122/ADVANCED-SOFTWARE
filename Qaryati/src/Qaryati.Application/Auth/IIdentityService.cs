namespace Qaryati.Application.Auth;

public record IdentityUserInfo(Guid Id, string Email, IList<string> Roles);

public interface IIdentityService
{
    Task<(bool Succeeded, IEnumerable<string> Errors)> CreateUserAsync(string email, string password);
    Task<IdentityUserInfo?> ValidateCredentialsAsync(string email, string password);
    Task<(bool Succeeded, IEnumerable<string> Errors)> AssignRoleAsync(Guid userId, string role);
    Task<IList<string>?> GetRolesAsync(Guid userId);
    Task<(bool Succeeded, IEnumerable<string> Errors)> SetRolesAsync(Guid userId, IEnumerable<string> roles);
    Task<(bool Succeeded, IEnumerable<string> Errors)> RemoveRoleAsync(Guid userId, string role);
}
