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
}

