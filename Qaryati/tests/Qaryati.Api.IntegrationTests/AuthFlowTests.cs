using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Qaryati.Api.Controllers.Auth;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Auth;
using Qaryati.Contracts.DTO.Responses.Auth;

namespace Qaryati.Api.IntegrationTests;

public class AuthFlowTests
{
    private readonly Mock<IAuthService> _authService = new();

    private AuthController CreateController() => new(_authService.Object);

    [Fact]
    public async Task Register_ValidRequest_Returns201WithEmptyBody()
    {
        var request = new RegisterRequest { Email = "auth@qaryati.test", Password = "Passw0rd!" };
        _authService.Setup(s => s.RegisterAsync(request)).Returns(Task.CompletedTask);

        var result = await CreateController().Register(request);

        var status = Assert.IsType<StatusCodeResult>(result);
        Assert.Equal(StatusCodes.Status201Created, status.StatusCode);
        _authService.Verify(s => s.RegisterAsync(request), Times.Once);
        _authService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Register_ServiceRejectsRequest_PropagatesError()
    {
        var request = new RegisterRequest { Email = "short@qaryati.test", Password = "short" };
        _authService.Setup(s => s.RegisterAsync(request))
            .ThrowsAsync(new InvalidOperationException("Password is too short."));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateController().Register(request));

        Assert.Equal("Password is too short.", error.Message);
        _authService.Verify(s => s.RegisterAsync(request), Times.Once);
        _authService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Register_DuplicateEmail_PropagatesServiceError()
    {
        var request = new RegisterRequest { Email = "duplicate@qaryati.test", Password = "Passw0rd!" };
        _authService.Setup(s => s.RegisterAsync(request))
            .ThrowsAsync(new InvalidOperationException("Email already exists."));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateController().Register(request));

        Assert.Equal("Email already exists.", error.Message);
        _authService.Verify(s => s.RegisterAsync(request), Times.Once);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenAndExpiry()
    {
        var request = new LoginRequest { Email = "auth@qaryati.test", Password = "Passw0rd!" };
        var expiresAt = DateTime.UtcNow.AddHours(1);
        _authService.Setup(s => s.LoginAsync(request))
            .ReturnsAsync(new AuthResponse { Token = "signed-token", ExpiresAt = expiresAt });

        var result = await CreateController().Login(request);

        var body = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<AuthResponse>(body.Value);
        Assert.Equal("signed-token", response.Token);
        Assert.Equal(expiresAt, response.ExpiresAt);
        _authService.Verify(s => s.LoginAsync(request), Times.Once);
        _authService.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("wrong-password")]
    [InlineData("unknown-email")]
    public async Task Login_InvalidCredentials_Returns401(string password)
    {
        var request = new LoginRequest { Email = "nobody@qaryati.test", Password = password };
        _authService.Setup(s => s.LoginAsync(request)).ReturnsAsync((AuthResponse?)null);

        var result = await CreateController().Login(request);

        Assert.IsType<UnauthorizedResult>(result);
        _authService.Verify(s => s.LoginAsync(request), Times.Once);
        _authService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetRoles_ReturnsRolesFromTheMockedIdentity()
    {
        var userId = Guid.NewGuid();
        _authService.Setup(s => s.GetRolesAsync(userId))
            .ReturnsAsync(new[] { "Editor" });

        var result = await CreateController().GetRoles(userId);

        var body = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<UserRolesResponse>(body.Value);
        Assert.Equal(userId, response.UserId);
        Assert.Equal(["Editor"], response.Roles);
        _authService.Verify(s => s.GetRolesAsync(userId), Times.Once);
        _authService.VerifyNoOtherCalls();
    }
}
