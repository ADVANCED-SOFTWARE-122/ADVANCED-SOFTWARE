using System.Security.Cryptography;
using System.Text.Json;

namespace Qaryati.Application.Jobs;

public static class JobRequestHasher
{
    public static string ComputeHash(EnqueueJobRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var fileHash = request.FileContent is null ? null : Convert.ToHexString(SHA256.HashData(request.FileContent));
        var content = JsonSerializer.SerializeToUtf8Bytes(new
        {
            Type = (int)request.Type,
            request.Payload,
            FileHash = fileHash
        });
        return Convert.ToHexString(SHA256.HashData(content));
    }
}
