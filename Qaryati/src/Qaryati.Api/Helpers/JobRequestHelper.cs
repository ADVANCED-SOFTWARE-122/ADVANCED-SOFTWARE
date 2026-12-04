using System.Security.Claims;

namespace Qaryati.Api.Helpers;

public static class JobRequestHelper
{
    public static bool TryGetOwnerId(ClaimsPrincipal user, out Guid ownerId)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        return Guid.TryParse(userId, out ownerId) && ownerId != Guid.Empty;
    }

    public static bool IsValidIdempotencyKey(string? key)
    {
        return !string.IsNullOrWhiteSpace(key) && key.Trim().Length <= 200;
    }
}
