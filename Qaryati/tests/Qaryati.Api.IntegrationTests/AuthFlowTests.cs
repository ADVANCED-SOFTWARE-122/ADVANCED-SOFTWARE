using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using Qaryati.Contracts.DTO.Requests.Auth;
using Qaryati.TestCommon;
using Xunit;

namespace Qaryati.Api.IntegrationTests;

[Collection("api")]
public class AuthFlowTests : IntegrationTest
{
    private readonly HttpClient _anonymous;

    public AuthFlowTests(QaryatiApiFactory factory) : base(factory)
    {
        _anonymous = factory.CreateClient();
    }

    [Fact]
    public async Task Register_ValidRequest_Returns201WithEmptyBody()
    {
        var response = await _anonymous.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterRequest { Email = $"auth-201-{Guid.NewGuid():N}@qaryati.test", Password = AuthSteps.Password });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Register_ShortPassword_Returns400()
    {
        var response = await _anonymous.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterRequest { Email = $"auth-short-{Guid.NewGuid():N}@qaryati.test", Password = "short" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns500Problem()
    {
        
        var email = $"auth-dup-{Guid.NewGuid():N}@qaryati.test";
        await AuthSteps.RegisterAsync(Factory, email);

        var response = await _anonymous.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterRequest { Email = email, Password = AuthSteps.Password });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenAndExpiry()
    {
        var email = $"auth-login-{Guid.NewGuid():N}@qaryati.test";
        await AuthSteps.RegisterAsync(Factory, email);

        var response = await _anonymous.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest { Email = email, Password = AuthSteps.Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<Contracts.DTO.Responses.Auth.AuthResponse>();
        Assert.False(string.IsNullOrWhiteSpace(body!.Token));
        Assert.True(body.ExpiresAt > DateTime.UtcNow.AddMinutes(50));
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var email = $"auth-wrong-{Guid.NewGuid():N}@qaryati.test";
        await AuthSteps.RegisterAsync(Factory, email);

        var response = await _anonymous.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest { Email = email, Password = "Passw0rd!nope" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_UnknownEmail_Returns401()
    {
        var response = await _anonymous.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest { Email = "nobody@qaryati.test", Password = AuthSteps.Password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IssuedToken_CarriesSubjectEmailAndRoles()
    {
        var (userId, client) = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");

        var token = client.DefaultRequestHeaders.Authorization!.Parameter!;
        var jwt = new JsonWebToken(token);

        Assert.Equal(userId.ToString(), jwt.Subject);
        Assert.Contains(jwt.Claims, c => c.Type == "email" && c.Value.EndsWith("@qaryati.test"));
        
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == "Editor");
    }
}
