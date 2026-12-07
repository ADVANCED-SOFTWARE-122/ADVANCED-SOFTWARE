using System.ComponentModel.DataAnnotations;

namespace Qaryati.Contracts.DTO.Requests.Auth;

public class AssignRoleRequest
{
    [Required]
    public string Role { get; init; } = string.Empty;
}
