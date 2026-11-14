using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.IdentityModel.JsonWebTokens;
using Qaryati.Contracts.DTO.Requests.Auth;
using Qaryati.Contracts.DTO.Responses.Auth;
using Xunit;

namespace Qaryati.TestCommon;

// the auth flow is always the same: register -> (admin assigns a role) -> login -> bearer header
public static class AuthSteps
{
    public const string Password = "Passw0rd!pass";

    public static async Task<HttpClient> RegisterAndLoginAsync(QaryatiApiFactory factory, string? email = null)
    {
        email ??= $"user-{Guid.NewGuid():N}@qaryati.test";
        await RegisterAsync(factory, email);
        var token = await GetTokenAsync(factory, email, Password);
        return Login(factory, token);
    }

    public static async Task<(Guid UserId, HttpClient Client)> RegisterAndPromoteAsync(
        QaryatiApiFactory factory, string role, string? email = null)
    {
        email ??= $"user-{Guid.NewGuid():N}@qaryati.test";
        await RegisterAsync(factory, email);

        // the user id comes from the token, roles only appear in tokens issued
        // after the assignment, so the final login happens at the end
        var token = await GetTokenAsync(factory, email, Password);
        var userId = GetUserId(token);

        var admin = await AdminClientAsync(factory);
        var assign = await admin.PostAsJsonAsync(
            $"/api/v1/auth/users/{userId}/roles", new AssignRoleRequest { Role = role });
        Assert.Equal(HttpStatusCode.NoContent, assign.StatusCode);

        return (userId, Login(factory, await GetTokenAsync(factory, email, Password)));
    }

    public static async Task<HttpClient> RegisterAsync(QaryatiApiFactory factory, string? email = null)
    {
        email ??= $"user-{Guid.NewGuid():N}@qaryati.test";

        var anonymous = factory.CreateClient();
        var register = await anonymous.PostAsJsonAsync(
            "/api/v1/auth/register", new RegisterRequest { Email = email, Password = Password });
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);

        return anonymous;
    }

    public static async Task<HttpClient> AdminClientAsync(QaryatiApiFactory factory)
    {
        var token = await GetTokenAsync(factory, QaryatiApiFactory.AdminEmail, QaryatiApiFactory.AdminPassword);
        return Login(factory, token);
    }

    public static HttpClient Login(QaryatiApiFactory factory, string token)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public static async Task<string> GetTokenAsync(QaryatiApiFactory factory, string email, string password)
    {
        var anonymous = factory.CreateClient();
        var response = await anonymous.PostAsJsonAsync(
            "/api/v1/auth/login", new LoginRequest { Email = email, Password = password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.False(string.IsNullOrWhiteSpace(body!.Token));
        return body.Token;
    }

    public static Guid GetUserId(string token) => Guid.Parse(new JsonWebToken(token).Subject);
}
