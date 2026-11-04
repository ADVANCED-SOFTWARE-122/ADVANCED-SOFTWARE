using Moq;
using Xunit;
using Qaryati.Application.Auth;
using Qaryati.Application.Services.Classes;
using Qaryati.Contracts.DTO.Requests.Auth;

namespace Qaryati.Application.UnitTests.Services;

public class AuthServiceTests
{
    private readonly Mock<IIdentityService> _identity = new();
    private readonly Mock<IJwtTokenService> _token = new();

    private AuthService Create()
    {
        return new AuthService(_identity.Object, _token.Object);
    }

    [Fact]
    public async Task RegisterAsync_Success_DoesNotThrow()
    {
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "Password123!"
        };

        _identity.Setup(x => x.CreateUserAsync(request.Email, request.Password))
            .ReturnsAsync((true, Enumerable.Empty<string>()));

        await Create().RegisterAsync(request);

        _identity.Verify(x => x.CreateUserAsync(request.Email, request.Password), Times.Once);
        _token.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RegisterAsync_Failed_ThrowsException()
    {
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "Password123!"
        };

        _identity.Setup(x => x.CreateUserAsync(request.Email, request.Password))
            .ReturnsAsync((false, new[] { "Email already exists", "Invalid password" }.AsEnumerable()));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Create().RegisterAsync(request)
        );

        Assert.Equal("Email already exists Invalid password", exception.Message);

        _identity.Verify(x => x.CreateUserAsync(request.Email, request.Password), Times.Once);
        _token.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task LoginAsync_InvalidCredentials_ReturnsNull()
    {
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "WrongPassword"
        };

        _identity.Setup(x => x.ValidateCredentialsAsync(request.Email, request.Password))
            .ReturnsAsync((IdentityUserInfo?)null);

        var result = await Create().LoginAsync(request);

        Assert.Null(result);

        _identity.Verify(x => x.ValidateCredentialsAsync(request.Email, request.Password), Times.Once);
        _token.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "Password123!"
        };

        var userId = Guid.NewGuid();
        var roles = new List<string> { "User" };
        var user = new IdentityUserInfo(userId, request.Email, roles);
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _identity.Setup(x => x.ValidateCredentialsAsync(request.Email, request.Password))
            .ReturnsAsync(user);

        _token.Setup(x => x.Generate(userId, request.Email, roles))
            .Returns(("test-jwt-token", expiresAt));

        var result = await Create().LoginAsync(request);

        Assert.NotNull(result);
        Assert.Equal("test-jwt-token", result.Token);
        Assert.Equal(expiresAt, result.ExpiresAt);

        _identity.Verify(x => x.ValidateCredentialsAsync(request.Email, request.Password), Times.Once);
        _token.Verify(x => x.Generate(userId, request.Email, roles), Times.Once);
    }


    [Fact]
    public async Task AssignRoleAsync_InvalidRole_ThrowsException()
    {
        var userId = Guid.NewGuid();
        var role = "InvalidRole";

        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => Create().AssignRoleAsync(userId, role)
        );

        Assert.Equal("Invalid role 'InvalidRole'.", exception.Message);

        _identity.VerifyNoOtherCalls();
        _token.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task AssignRoleAsync_ValidRole_AssignsSuccessfully()
    {
        var userId = Guid.NewGuid();
        var role = Role.Admin.ToString();

        _identity.Setup(x => x.AssignRoleAsync(userId, role))
            .ReturnsAsync((true, Enumerable.Empty<string>()));

        await Create().AssignRoleAsync(userId, role);

        _identity.Verify(x => x.AssignRoleAsync(userId, role), Times.Once);
        _token.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task AssignRoleAsync_Failed_ThrowsException()
    {
        var userId = Guid.NewGuid();
        var role = Role.Admin.ToString();

        _identity.Setup(x => x.AssignRoleAsync(userId, role))
            .ReturnsAsync((false, new[] { "User not found" }.AsEnumerable()));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Create().AssignRoleAsync(userId, role)
        );

        Assert.Equal("User not found", exception.Message);

        _identity.Verify(x => x.AssignRoleAsync(userId, role), Times.Once);
        _token.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task AssignRoleAsync_LowercaseRole_AssignsSuccessfully()
    {
        var userId = Guid.NewGuid();
        var role = Role.Admin.ToString().ToLowerInvariant();
        var expectedRole = Role.Admin.ToString();

        _identity.Setup(x => x.AssignRoleAsync(userId, expectedRole))
            .ReturnsAsync((true, Enumerable.Empty<string>()));

        await Create().AssignRoleAsync(userId, role);

        _identity.Verify(x => x.AssignRoleAsync(userId, expectedRole), Times.Once);
        _token.VerifyNoOtherCalls();
    }
}

