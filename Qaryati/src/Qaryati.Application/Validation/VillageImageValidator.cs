using Microsoft.AspNetCore.Http;

namespace Qaryati.Application.Villages.Validation;

public static class VillageImageValidator
{
    private const long MaxFileSize = 5 * 1024 * 1024;

    public static string Validate(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            throw new ArgumentException("Image file is required.");

        if (file.Length > MaxFileSize)
            throw new ArgumentException("Image size must not exceed 5 MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        var expectedContentType = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => throw new ArgumentException(
                "Only JPG, PNG and WEBP images are allowed.")
        };

        if (file.ContentType != expectedContentType)
            throw new ArgumentException("Invalid image content type.");

        return extension;
    }

    public static void ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Image title is required.");

        if (title.Trim().Length > 300)
            throw new ArgumentException(
                "Image title must not exceed 300 characters.");
    }

    public static void ValidateDescription(string? description)
    {
        if (description?.Length > 2000)
            throw new ArgumentException(
                "Image description must not exceed 2000 characters.");
    }
}
