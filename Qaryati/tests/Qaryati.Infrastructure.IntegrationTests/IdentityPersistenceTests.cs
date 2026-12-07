using Microsoft.AspNetCore.Identity;
using Moq;
using Qaryati.Application.Auth;
using Qaryati.Infrastructure.Identity;

namespace Qaryati.Infrastructure.IntegrationTests;

public class IdentityPersistenceTests
{
    private static Mock<UserManager<ApplicationUser>> CreateUserManager() =>
        new(Mock.Of<IUserStore<ApplicationUser>>(), null!, null!, null!, null!, null!, null!, null!, null!);

    [Fact]
    public async Task CreateUser_HashesPassword_AndPersistsUser()
    {
        var users = CreateUserManager();
        users.Setup(u => u.CreateAsync(It.IsAny<ApplicationUser>(), "Passw0rd!"))
            .Callback<ApplicationUser, string>((user, _) => user.PasswordHash = "hashed-password")
            .ReturnsAsync(IdentityResult.Success);
        var service = new IdentityService(users.Object);

        var result = await service.CreateUserAsync("persist@qaryati.test", "Passw0rd!");

        Assert.True(result.Succeeded);
        users.Verify(u => u.CreateAsync(
            It.Is<ApplicationUser>(user => user.Email == "persist@qaryati.test" &&
                                          user.PasswordHash == "hashed-password"),
            "Passw0rd!"), Times.Once);
    }

    [Fact]
    public async Task CreateUser_DuplicateEmail_Fails()
    {
        var users = CreateUserManager();
        users.Setup(u => u.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Duplicate email" }));
        var service = new IdentityService(users.Object);

        var result = await service.CreateUserAsync("dupuser@qaryati.test", "Passw0rd!");

        Assert.False(result.Succeeded);
        Assert.Contains("Duplicate email", result.Errors);
    }

    [Fact]
    public async Task Roles_AssignedThroughUserManager_AreReturned()
    {
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId, UserName = "roleuser@qaryati.test", Email = "roleuser@qaryati.test" };
        var users = CreateUserManager();
        users.Setup(u => u.FindByIdAsync(userId.ToString())).ReturnsAsync(user);
        users.Setup(u => u.IsInRoleAsync(user, "Verifier")).ReturnsAsync(false);
        users.Setup(u => u.AddToRoleAsync(user, "Verifier")).ReturnsAsync(IdentityResult.Success);
        users.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Verifier" });
        var service = new IdentityService(users.Object);

        var assigned = await service.AssignRoleAsync(userId, "Verifier");
        var roles = await service.GetRolesAsync(userId);

        Assert.True(assigned.Succeeded);
        Assert.Contains("Verifier", roles!);
        users.Verify(u => u.AddToRoleAsync(user, "Verifier"), Times.Once);
    }

    [Fact]
    public async Task ValidateCredentials_UnknownUser_ReturnsNull()
    {
        var users = CreateUserManager();
        users.Setup(u => u.FindByEmailAsync(It.IsAny<string>())).ReturnsAsync((ApplicationUser?)null);
        var service = new IdentityService(users.Object);

        Assert.Null(await service.ValidateCredentialsAsync("Case@Qaryati.Test", "Passw0rd!"));
        users.Verify(u => u.CheckPasswordAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ValidateCredentials_ValidUser_ReturnsInfoWithRoles()
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "login@qaryati.test",
            Email = "login@qaryati.test"
        };
        var users = CreateUserManager();
        users.Setup(u => u.FindByEmailAsync(user.Email)).ReturnsAsync(user);
        users.Setup(u => u.CheckPasswordAsync(user, "Passw0rd!")).ReturnsAsync(true);
        users.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Editor" });
        var service = new IdentityService(users.Object);

        var info = await service.ValidateCredentialsAsync(user.Email!, "Passw0rd!");

        Assert.NotNull(info);
        Assert.Equal(user.Id, info!.Id);
        Assert.Contains("Editor", info.Roles);
    }
}
