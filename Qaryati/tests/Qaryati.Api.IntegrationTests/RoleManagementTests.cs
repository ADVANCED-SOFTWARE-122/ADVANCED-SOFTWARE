using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Qaryati.Api.Controllers.Auth;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Auth;
using Qaryati.Contracts.DTO.Responses.Auth;

namespace Qaryati.Api.IntegrationTests;

public class RoleManagementTests
{
    private readonly Mock<IAuthService> _authService = new();

    private AuthController CreateController() => new(_authService.Object);

    [Theory]
    [InlineData(nameof(AuthController.AssignRole))]
    [InlineData(nameof(AuthController.GetRoles))]
    [InlineData(nameof(AuthController.HasRole))]
    [InlineData(nameof(AuthController.SetRoles))]
    [InlineData(nameof(AuthController.RemoveRole))]
    public void RoleEndpoints_RequireAdminRole(string actionName)
    {
        var method = typeof(AuthController).GetMethod(actionName);
        var authorize = method!.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(authorize);
        Assert.Equal("Admin", authorize!.Roles);
    }

    [Fact]
    public async Task Admin_CanAssignAndReadRoles()
    {
        var userId = Guid.NewGuid();
        var request = new AssignRoleRequest { Role = "Editor" };
        _authService.Setup(s => s.AssignRoleAsync(userId, "Editor")).Returns(Task.CompletedTask);
        _authService.Setup(s => s.GetRolesAsync(userId)).ReturnsAsync(new[] { "Editor" });

        var controller = CreateController();
        var assign = await controller.AssignRole(userId, request);
        var roles = await controller.GetRoles(userId);

        Assert.IsType<NoContentResult>(assign);
        var body = Assert.IsType<OkObjectResult>(roles);
        var response = Assert.IsType<UserRolesResponse>(body.Value);
        Assert.Equal(userId, response.UserId);
        Assert.Equal(new[] { "Editor" }, response.Roles);
        _authService.Verify(s => s.AssignRoleAsync(userId, "Editor"), Times.Once);
        _authService.Verify(s => s.GetRolesAsync(userId), Times.Once);
    }

    [Fact]
    public async Task AssignRole_IsIdempotent()
    {
        var userId = Guid.NewGuid();
        var request = new AssignRoleRequest { Role = "Verifier" };
        _authService.Setup(s => s.AssignRoleAsync(userId, "Verifier")).Returns(Task.CompletedTask);

        var controller = CreateController();
        var first = await controller.AssignRole(userId, request);
        var second = await controller.AssignRole(userId, request);

        Assert.IsType<NoContentResult>(first);
        Assert.IsType<NoContentResult>(second);
        _authService.Verify(s => s.AssignRoleAsync(userId, "Verifier"), Times.Exactly(2));
    }

    [Fact]
    public async Task SetRoles_ReplacesExistingRoles()
    {
        var userId = Guid.NewGuid();
        var request = new SetRolesRequest { Roles = ["Verifier"] };
        _authService.Setup(s => s.SetRolesAsync(userId, request.Roles)).Returns(Task.CompletedTask);

        var result = await CreateController().SetRoles(userId, request);

        Assert.IsType<NoContentResult>(result);
        _authService.Verify(s => s.SetRolesAsync(userId, request.Roles), Times.Once);
    }

    [Fact]
    public async Task RemoveRole_TakesTheRoleAway()
    {
        var userId = Guid.NewGuid();
        _authService.Setup(s => s.RemoveRoleAsync(userId, "Editor")).Returns(Task.CompletedTask);
        _authService.Setup(s => s.HasRoleAsync(userId, "Editor")).ReturnsAsync(false);

        var controller = CreateController();
        var remove = await controller.RemoveRole(userId, "Editor");
        var has = await controller.HasRole(userId, "Editor");

        Assert.IsType<NoContentResult>(remove);
        var body = Assert.IsType<OkObjectResult>(has);
        Assert.False(Assert.IsType<HasRoleResponse>(body.Value).HasRole);
        _authService.Verify(s => s.RemoveRoleAsync(userId, "Editor"), Times.Once);
        _authService.Verify(s => s.HasRoleAsync(userId, "Editor"), Times.Once);
    }

    [Fact]
    public async Task HasRole_ReportsTrueAndFalse()
    {
        var userId = Guid.NewGuid();
        _authService.Setup(s => s.HasRoleAsync(userId, "Verifier")).ReturnsAsync(true);
        _authService.Setup(s => s.HasRoleAsync(userId, "Admin")).ReturnsAsync(false);

        var controller = CreateController();
        var yes = await controller.HasRole(userId, "Verifier");
        var no = await controller.HasRole(userId, "Admin");

        Assert.True(Assert.IsType<OkObjectResult>(yes).Value is HasRoleResponse { HasRole: true });
        Assert.True(Assert.IsType<OkObjectResult>(no).Value is HasRoleResponse { HasRole: false });
        _authService.Verify(s => s.HasRoleAsync(userId, "Verifier"), Times.Once);
        _authService.Verify(s => s.HasRoleAsync(userId, "Admin"), Times.Once);
    }

    [Fact]
    public async Task AssignRole_UnknownRoleName_PropagatesServiceError()
    {
        var userId = Guid.NewGuid();
        var request = new AssignRoleRequest { Role = "SuperUser" };
        _authService.Setup(s => s.AssignRoleAsync(userId, "SuperUser"))
            .ThrowsAsync(new ArgumentException("Invalid role 'SuperUser'."));

        var error = await Assert.ThrowsAsync<ArgumentException>(
            () => CreateController().AssignRole(userId, request));

        Assert.Equal("Invalid role 'SuperUser'.", error.Message);
        _authService.Verify(s => s.AssignRoleAsync(userId, "SuperUser"), Times.Once);
    }

    [Fact]
    public async Task GetRoles_UnknownUser_PropagatesServiceError()
    {
        var userId = Guid.NewGuid();
        _authService.Setup(s => s.GetRolesAsync(userId))
            .ThrowsAsync(new KeyNotFoundException("User not found."));

        var error = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => CreateController().GetRoles(userId));

        Assert.Equal("User not found.", error.Message);
        _authService.Verify(s => s.GetRolesAsync(userId), Times.Once);
    }
}
