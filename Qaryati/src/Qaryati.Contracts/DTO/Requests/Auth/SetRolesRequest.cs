using System.ComponentModel.DataAnnotations;

namespace Qaryati.Contracts.DTO.Requests.Auth;

public class SetRolesRequest
{
    [Required]
    public List<string> Roles { get; init; } = new();
}
