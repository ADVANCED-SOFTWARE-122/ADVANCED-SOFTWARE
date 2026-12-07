using System.Text.RegularExpressions;
namespace Qaryati.Domain.Common.Validators;

public static partial class SlugValidator
{
    private static readonly Regex SlugPattern = new(
        @"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static bool IsValid(string? slug)
    {
        return !string.IsNullOrWhiteSpace(slug)
            && SlugPattern.IsMatch(slug);
    }
    public static string Normalize(string slug)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        return slug.Trim().ToLowerInvariant();
    }
}
