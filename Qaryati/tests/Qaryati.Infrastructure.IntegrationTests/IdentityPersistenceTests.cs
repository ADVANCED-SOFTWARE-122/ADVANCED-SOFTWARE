using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Qaryati.Infrastructure.Identity;
using Qaryati.Infrastructure.Persistence;
using Xunit;

namespace Qaryati.Infrastructure.IntegrationTests;

public class IdentityPersistenceTests
{
    private static async Task<ServiceProvider> BuildProvider()
    {
        await TestDb.EnsureMigratedAsync();

        var services = new ServiceCollection();
        services.AddDbContext<QaryatiDbContext>(options =>
            options.UseNpgsql(Qaryati.TestCommon.QaryatiTestDb.ConnectionString));
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<QaryatiDbContext>();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task CreateUser_HashesPassword_AndPersistsUser()
    {
        using var provider = await BuildProvider();
        var users = provider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"persist-{Guid.NewGuid():N}@qaryati.test";
        var user = new ApplicationUser { Id = Guid.NewGuid(), UserName = email, Email = email, EmailConfirmed = true };
        var result = await users.CreateAsync(user, "Passw0rd!");

        Assert.True(result.Succeeded, string.Join(", ", result.Errors.Select(e => e.Description)));

        var loaded = await users.FindByEmailAsync(email);
        Assert.NotNull(loaded);
        Assert.False(string.IsNullOrEmpty(loaded!.PasswordHash));
    }

    [Fact]
    public async Task CreateUser_DuplicateEmail_Fails()
    {
        using var provider = await BuildProvider();
        var users = provider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"dupuser-{Guid.NewGuid():N}@qaryati.test";
        await users.CreateAsync(
            new ApplicationUser { Id = Guid.NewGuid(), UserName = email, Email = email, EmailConfirmed = true },
            "Passw0rd!");

        var result = await users.CreateAsync(
            new ApplicationUser { Id = Guid.NewGuid(), UserName = email, Email = email, EmailConfirmed = true },
            "Passw0rd!");

        Assert.False(result.Succeeded);
        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public async Task Roles_AssignedThroughUserManager_Persist()
    {
        using var provider = await BuildProvider();
        var users = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = provider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        var role = "Verifier-" + Guid.NewGuid().ToString("N")[..8];
        await roles.CreateAsync(new IdentityRole<Guid>(role));

        var email = $"roleuser-{Guid.NewGuid():N}@qaryati.test";
        var user = new ApplicationUser { Id = Guid.NewGuid(), UserName = email, Email = email, EmailConfirmed = true };
        await users.CreateAsync(user, "Passw0rd!");

        await users.AddToRoleAsync(user, role);
        Assert.True(await users.IsInRoleAsync(user, role));

        // a fresh context should still see the membership
        await using var fresh = await TestDb.CreateContextAsync();
        var memberships = await fresh.Set<IdentityUserRole<Guid>>()
            .Where(membership => membership.UserId == user.Id)
            .ToListAsync();
        Assert.NotEmpty(memberships);
    }

    [Fact]
    public async Task FindByEmailAsync_IsCaseInsensitive()
    {
        using var provider = await BuildProvider();
        var users = provider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"Case-{Guid.NewGuid():N}@Qaryati.Test";
        await users.CreateAsync(
            new ApplicationUser { Id = Guid.NewGuid(), UserName = email, Email = email, EmailConfirmed = true },
            "Passw0rd!");

        Assert.NotNull(await users.FindByEmailAsync(email.ToLower()));
        Assert.NotNull(await users.FindByEmailAsync(email.ToUpper()));
    }
}
