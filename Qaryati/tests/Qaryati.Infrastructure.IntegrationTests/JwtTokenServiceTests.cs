using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Qaryati.Infrastructure.Auth;

namespace Qaryati.Infrastructure.IntegrationTests;

public class JwtTokenServiceTests
{
    [Fact]
    public void Generate_ReturnsTokenWithExpectedClaimsAndExpiry()
    {
        var options = Options.Create(new JwtOptions
        {
            Key = "super-secret-key-for-tests-1234567890",
            Issuer = "qaryati-test",
            Audience = "qaryati-clients",
            ExpirationMinutes = 60
        });
        var service = new JwtTokenService(options);
        var userId = Guid.NewGuid();
        var before = DateTime.UtcNow;

        var (token, expiresAt) = service.Generate(userId, "user@example.com", ["Admin", "Editor"]);

        var after = DateTime.UtcNow;
        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(token);

        Assert.Equal("qaryati-test", jwt.Issuer);
        Assert.Contains("qaryati-clients", jwt.Audiences);
        Assert.Equal(userId.ToString(), jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value);
        Assert.Equal("user@example.com", jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email).Value);
        Assert.NotEmpty(jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti).Value);
        Assert.Equal(["Admin", "Editor"], jwt.Claims.Where(c => c.Type == ClaimTypes.Role || c.Type == "role").Select(c => c.Value).ToArray());
        Assert.InRange(expiresAt, before.AddMinutes(59), after.AddMinutes(61));
    }
}
