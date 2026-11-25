using System.Net;
using System.Net.Http.Json;
using Qaryati.Contracts.DTO.Requests.Auth;
using Qaryati.Contracts.DTO.Responses.Auth;
using Qaryati.TestCommon;
using Xunit;

namespace Qaryati.Api.IntegrationTests;

[Collection("api")]
public class RoleManagementTests(QaryatiApiFactory factory) : IntegrationTest(factory)
{
    public static IEnumerable<object[]> RoleEndpoints()
    {
        yield return ["POST", "/api/v1/auth/users/{0}/roles"];
        yield return ["GET", "/api/v1/auth/users/{0}/roles"];
        yield return ["GET", "/api/v1/auth/users/{0}/roles/Admin"];
        yield return ["PUT", "/api/v1/auth/users/{0}/roles"];
        yield return ["DELETE", "/api/v1/auth/users/{0}/roles/Admin"];
    }

    private static async Task<HttpResponseMessage> SendAsync(
        HttpClient client, string method, string path)
    {
        return method switch
        {
            "POST" => await client.PostAsJsonAsync(path, new AssignRoleRequest { Role = "Editor" }),
            "PUT" => await client.PutAsJsonAsync(path, new SetRolesRequest { Roles = ["Editor"] }),
            "DELETE" => await client.DeleteAsync(path),
            _ => await client.GetAsync(path)
        };
    }

    [Theory]
    [MemberData(nameof(RoleEndpoints))]
    public async Task RoleEndpoints_RequireLogin(string method, string pathTemplate)
    {
        var anonymous = Factory.CreateClient();
        var path = string.Format(pathTemplate, Guid.NewGuid());

        var response = await SendAsync(anonymous, method, path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(RoleEndpoints))]
    public async Task RoleEndpoints_RejectNonAdmin(string method, string pathTemplate)
    {
        var editor = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var path = string.Format(pathTemplate, editor.UserId);

        var response = await SendAsync(editor.Client, method, path);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanAssignAndReadRoles()
    {
        var email = $"assigned-{Guid.NewGuid():N}@qaryati.test";
        await AuthSteps.RegisterAsync(Factory, email);
        var token = await AuthSteps.GetTokenAsync(Factory, email, AuthSteps.Password);
        var userId = AuthSteps.GetUserId(token);

        var admin = await AuthSteps.AdminClientAsync(Factory);

        var assign = await admin.PostAsJsonAsync($"/api/v1/auth/users/{userId}/roles",
            new AssignRoleRequest { Role = "Editor" });
        Assert.Equal(HttpStatusCode.NoContent, assign.StatusCode);

        var roles = await admin.GetAsync($"/api/v1/auth/users/{userId}/roles");
        Assert.Equal(HttpStatusCode.OK, roles.StatusCode);
        var body = await roles.Content.ReadFromJsonAsync<UserRolesResponse>();
        Assert.Equal(userId, body!.UserId);
        Assert.Equal(["Editor"], body.Roles);
    }

    [Fact]
    public async Task AssignRole_IsIdempotent()
    {
        var (userId, _) = await AuthSteps.RegisterAndPromoteAsync(Factory, "Verifier");
        var admin = await AuthSteps.AdminClientAsync(Factory);

        var first = await admin.PostAsJsonAsync($"/api/v1/auth/users/{userId}/roles",
            new AssignRoleRequest { Role = "Verifier" });
        var second = await admin.PostAsJsonAsync($"/api/v1/auth/users/{userId}/roles",
            new AssignRoleRequest { Role = "Verifier" });

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, second.StatusCode);

        var roles = await (await admin.GetAsync($"/api/v1/auth/users/{userId}/roles"))
            .Content.ReadFromJsonAsync<UserRolesResponse>();
        Assert.Equal(["Verifier"], roles!.Roles);
    }

    [Fact]
    public async Task SetRoles_ReplacesExistingRoles()
    {
        var (userId, _) = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var admin = await AuthSteps.AdminClientAsync(Factory);

        var replace = await admin.PutAsJsonAsync($"/api/v1/auth/users/{userId}/roles",
            new SetRolesRequest { Roles = ["Verifier"] });

        Assert.Equal(HttpStatusCode.NoContent, replace.StatusCode);
        var roles = await (await admin.GetAsync($"/api/v1/auth/users/{userId}/roles"))
            .Content.ReadFromJsonAsync<UserRolesResponse>();
        Assert.Equal(["Verifier"], roles!.Roles);
    }

    [Fact]
    public async Task RemoveRole_TakesTheRoleAway()
    {
        var (userId, _) = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var admin = await AuthSteps.AdminClientAsync(Factory);

        var remove = await admin.DeleteAsync($"/api/v1/auth/users/{userId}/roles/Editor");

        Assert.Equal(HttpStatusCode.NoContent, remove.StatusCode);
        var has = await (await admin.GetAsync($"/api/v1/auth/users/{userId}/roles/Editor"))
            .Content.ReadFromJsonAsync<HasRoleResponse>();
        Assert.False(has!.HasRole);
    }

    [Fact]
    public async Task HasRole_ReportsTrueAndFalse()
    {
        var (userId, _) = await AuthSteps.RegisterAndPromoteAsync(Factory, "Verifier");
        var admin = await AuthSteps.AdminClientAsync(Factory);

        var yes = await (await admin.GetAsync($"/api/v1/auth/users/{userId}/roles/Verifier"))
            .Content.ReadFromJsonAsync<HasRoleResponse>();
        var no = await (await admin.GetAsync($"/api/v1/auth/users/{userId}/roles/Admin"))
            .Content.ReadFromJsonAsync<HasRoleResponse>();

        Assert.True(yes!.HasRole);
        Assert.False(no!.HasRole);
    }

    [Fact]
    public async Task AssignRole_UnknownRoleName_Returns500Problem()
    {
        var (userId, _) = await AuthSteps.RegisterAndPromoteAsync(Factory, "Editor");
        var admin = await AuthSteps.AdminClientAsync(Factory);

        var response = await admin.PostAsJsonAsync($"/api/v1/auth/users/{userId}/roles",
            new AssignRoleRequest { Role = "SuperUser" });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task GetRoles_UnknownUser_Returns500Problem()
    {
        var admin = await AuthSteps.AdminClientAsync(Factory);

        var response = await admin.GetAsync($"/api/v1/auth/users/{Guid.NewGuid()}/roles");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
    }
}
