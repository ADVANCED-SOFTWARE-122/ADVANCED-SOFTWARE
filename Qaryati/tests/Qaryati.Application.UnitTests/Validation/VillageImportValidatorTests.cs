using Qaryati.Application.Validation;
using Qaryati.Contracts.DTO.Requests.Imports;
using Xunit;

namespace Qaryati.Application.UnitTests.Validation;

public class VillageImportValidatorTests
{
    private readonly VillageImportValidator _validator;

    public VillageImportValidatorTests()
    {
        _validator = new VillageImportValidator();
    }

    private VillageImportRequest CreateValidRequest()
    {
        return new VillageImportRequest
        {
            Name = "Test Village",
            Slug = "test-village",
            Governorate = "Nablus",
            Description = "Test village description"
        };
    }

    [Fact]
    public void Validate_ValidRequest_ShouldPass()
    {
        var request = CreateValidRequest();

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_EmptyName_ShouldFail(string? name)
    {
        var request = CreateValidRequest();
        request.Name = name;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.Name));
    }

    [Fact]
    public void Validate_NameExceedsMaximumLength_ShouldFail()
    {
        var request = CreateValidRequest();
        request.Name = new string('a', 151);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.Name));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_EmptySlug_ShouldFail(string? slug)
    {
        var request = CreateValidRequest();
        request.Slug = slug;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.Slug));
    }

    [Fact]
    public void Validate_SlugExceedsMaximumLength_ShouldFail()
    {
        var request = CreateValidRequest();
        request.Slug = new string('a', 151);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.Slug));
    }

    [Theory]
    [InlineData("Test-Village")]
    [InlineData("test village")]
    [InlineData("test_village")]
    [InlineData("-test-village")]
    [InlineData("test-village-")]
    [InlineData("test--village")]
    [InlineData("test@village")]
    public void Validate_InvalidSlugFormat_ShouldFail(string slug)
    {
        var request = CreateValidRequest();
        request.Slug = slug;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.Slug) && x.ErrorMessage == "Invalid village slug format.");
    }

    [Theory]
    [InlineData("village")]
    [InlineData("test-village")]
    [InlineData("village-123")]
    [InlineData("123")]
    public void Validate_ValidSlugFormat_ShouldPass(string slug)
    {
        var request = CreateValidRequest();
        request.Slug = slug;

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_EmptyGovernorate_ShouldFail(string? governorate)
    {
        var request = CreateValidRequest();
        request.Governorate = governorate;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.Governorate));
    }

    [Fact]
    public void Validate_GovernorateExceedsMaximumLength_ShouldFail()
    {
        var request = CreateValidRequest();
        request.Governorate = new string('a', 101);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.Governorate));
    }

    [Fact]
    public void Validate_DescriptionExceedsMaximumLength_ShouldFail()
    {
        var request = CreateValidRequest();
        request.Description = new string('a', 2001);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.Description));
    }

    [Fact]
    public void Validate_NullDescription_ShouldPass()
    {
        var request = CreateValidRequest();
        request.Description = null;

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_MaximumAllowedLengths_ShouldPass()
    {
        var request = CreateValidRequest();

        request.Name = new string('a', 150);
        request.Slug = new string('a', 150);
        request.Governorate = new string('a', 100);
        request.Description = new string('a', 2000);

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }
}
