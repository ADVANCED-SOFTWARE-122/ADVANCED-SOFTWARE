using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Requests.Auth;
using Qaryati.Contracts.DTO.Responses.Auth;

namespace Qaryati.Api.Controllers.Auth;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        await _authService.RegisterAsync(request);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var response = await _authService.LoginAsync(request);
        if (response is null) return Unauthorized();
        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("users/{userId:guid}/roles")]
    public async Task<IActionResult> AssignRole(Guid userId, AssignRoleRequest request)
    {
        await _authService.AssignRoleAsync(userId, request.Role);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("users/{userId:guid}/roles")]
    public async Task<IActionResult> GetRoles(Guid userId)
    {
        var roles = await _authService.GetRolesAsync(userId);
        return Ok(new UserRolesResponse { UserId = userId, Roles = roles });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("users/{userId:guid}/roles/{role}")]
    public async Task<IActionResult> HasRole(Guid userId, string role)
    {
        var has = await _authService.HasRoleAsync(userId, role);
        return Ok(new HasRoleResponse { UserId = userId, Role = role, HasRole = has });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("users/{userId:guid}/roles")]
    public async Task<IActionResult> SetRoles(Guid userId, SetRolesRequest request)
    {
        await _authService.SetRolesAsync(userId, request.Roles);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("users/{userId:guid}/roles/{role}")]
    public async Task<IActionResult> RemoveRole(Guid userId, string role)
    {
        await _authService.RemoveRoleAsync(userId, role);
        return NoContent();
    }
}
