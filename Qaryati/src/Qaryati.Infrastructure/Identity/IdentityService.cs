using Microsoft.AspNetCore.Identity;
using Qaryati.Application.Auth;

namespace Qaryati.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<(bool Succeeded, IEnumerable<string> Errors)> CreateUserAsync(string email, string password)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email
        };

        var result = await _userManager.CreateAsync(user, password);
        return (result.Succeeded, result.Errors.Select(e => e.Description));
    }

    public async Task<IdentityUserInfo?> ValidateCredentialsAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, password))
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        return new IdentityUserInfo(user.Id, user.Email!, roles);
    }

    public async Task<(bool Succeeded, IEnumerable<string> Errors)> AssignRoleAsync(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return (false, new[] { "User not found." });
        }

        if (await _userManager.IsInRoleAsync(user, role))
        {
            return (true, Array.Empty<string>());
        }

        var result = await _userManager.AddToRoleAsync(user, role);
        return (result.Succeeded, result.Errors.Select(e => e.Description));
    }

    public async Task<IList<string>?> GetRolesAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user is null ? null : await _userManager.GetRolesAsync(user);
    }

    public async Task<(bool Succeeded, IEnumerable<string> Errors)> SetRolesAsync(
        Guid userId, IEnumerable<string> roles)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return (false, new[] { "User not found." });
        }

        var target = roles.ToList();
        var current = await _userManager.GetRolesAsync(user);

        var toRemove = current.Except(target).ToList();
        var toAdd = target.Except(current).ToList();

        if (toRemove.Count > 0)
        {
            var removed = await _userManager.RemoveFromRolesAsync(user, toRemove);
            if (!removed.Succeeded)
            {
                return (false, removed.Errors.Select(e => e.Description));
            }
        }

        if (toAdd.Count > 0)
        {
            var added = await _userManager.AddToRolesAsync(user, toAdd);
            if (!added.Succeeded)
            {
                return (false, added.Errors.Select(e => e.Description));
            }
        }

        return (true, Array.Empty<string>());
    }

    public async Task<(bool Succeeded, IEnumerable<string> Errors)> RemoveRoleAsync(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return (false, new[] { "User not found." });
        }

        if (!await _userManager.IsInRoleAsync(user, role))
        {
            return (true, Array.Empty<string>());
        }

        var result = await _userManager.RemoveFromRoleAsync(user, role);
        return (result.Succeeded, result.Errors.Select(e => e.Description));
    }
}
