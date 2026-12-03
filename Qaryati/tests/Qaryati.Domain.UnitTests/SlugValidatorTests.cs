using Qaryati.Domain.Common.Validators;

namespace Qaryati.Domain.UnitTests;

public class SlugValidatorTests
{
    [Theory]
    [InlineData("village")]
    [InlineData("my-village")]
    [InlineData("village-123")]
    [InlineData("a1-b2-c3")]
    public void IsValid_ValidSlug_ReturnsTrue(string slug)
    {
        Assert.True(SlugValidator.IsValid(slug));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Village")]
    [InlineData("my village")]
    [InlineData("my_village")]
    [InlineData("-village")]
    [InlineData("village-")]
    [InlineData("my--village")]
    [InlineData("village!")]
    public void IsValid_InvalidSlug_ReturnsFalse(string? slug)
    {
        Assert.False(SlugValidator.IsValid(slug));
    }

    [Fact]
    public void Normalize_TrimmedAndLowercased()
    {
        var result = SlugValidator.Normalize("  My-Village  ");

        Assert.Equal("my-village", result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Normalize_NullOrWhitespace_Throws(string? slug)
    {
        Assert.ThrowsAny<ArgumentException>(() => SlugValidator.Normalize(slug!));
    }
}
