using Qaryati.Application.Validation;
using Qaryati.Contracts.DTO.Requests.Imports;
using Xunit;

namespace Qaryati.Application.UnitTests.Validation;

public class PopulationImportValidatorTests
{
    private readonly PopulationImportValidator _validator;

    public PopulationImportValidatorTests()
    {
        _validator = new PopulationImportValidator();
    }

    private PopulationImportRequest CreateValidRequest()
    {
        return new PopulationImportRequest
        {
            VillageSlug = "test-village",
            Population = 5000,
            ReferenceYear = 2025,
            SourceId = 1,
            Notes = "Test population record"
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
    public void Validate_EmptyVillageSlug_ShouldFail(string? slug)
    {
        var request = CreateValidRequest();
        request.VillageSlug = slug;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.VillageSlug));
    }

    [Fact]
    public void Validate_VillageSlugExceedsMaximumLength_ShouldFail()
    {
        var request = CreateValidRequest();
        request.VillageSlug = new string('a', 151);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.VillageSlug));
    }

    [Theory]
    [InlineData("Test-Village")]
    [InlineData("test village")]
    [InlineData("test_village")]
    [InlineData("-test-village")]
    [InlineData("test-village-")]
    [InlineData("test--village")]
    [InlineData("test@village")]
    public void Validate_InvalidVillageSlugFormat_ShouldFail(string slug)
    {
        var request = CreateValidRequest();
        request.VillageSlug = slug;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.VillageSlug));
    }

    [Theory]
    [InlineData("village")]
    [InlineData("test-village")]
    [InlineData("village-123")]
    [InlineData("123")]
    public void Validate_ValidVillageSlugFormat_ShouldPass(string slug)
    {
        var request = CreateValidRequest();
        request.VillageSlug = slug;

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_NullPopulation_ShouldFail()
    {
        var request = CreateValidRequest();
        request.Population = null;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.Population));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_NegativePopulation_ShouldFail(int population)
    {
        var request = CreateValidRequest();
        request.Population = population;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.Population));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(10000)]
    [InlineData(int.MaxValue)]
    public void Validate_ValidPopulation_ShouldPass(int population)
    {
        var request = CreateValidRequest();
        request.Population = population;

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_NullReferenceYear_ShouldFail()
    {
        var request = CreateValidRequest();
        request.ReferenceYear = null;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.ReferenceYear));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(2028)]
    [InlineData(3000)]
    public void Validate_InvalidReferenceYear_ShouldFail(int year)
    {
        var request = CreateValidRequest();
        request.ReferenceYear = year;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.ReferenceYear));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2025)]
    [InlineData(2027)]
    public void Validate_ValidReferenceYear_ShouldPass(int year)
    {
        var request = CreateValidRequest();
        request.ReferenceYear = year;

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_InvalidSourceId_ShouldFail(int sourceId)
    {
        var request = CreateValidRequest();
        request.SourceId = sourceId;

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.SourceId));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Validate_ValidSourceId_ShouldPass(int sourceId)
    {
        var request = CreateValidRequest();
        request.SourceId = sourceId;

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_NullSourceId_ShouldPass()
    {
        var request = CreateValidRequest();
        request.SourceId = null;

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_NotesExceedsMaximumLength_ShouldFail()
    {
        var request = CreateValidRequest();
        request.Notes = new string('a', 2001);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == nameof(request.Notes));
    }

    [Fact]
    public void Validate_NullNotes_ShouldPass()
    {
        var request = CreateValidRequest();
        request.Notes = null;

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_MaximumAllowedLengths_ShouldPass()
    {
        var request = CreateValidRequest();
        request.VillageSlug = new string('a', 150);
        request.Notes = new string('a', 2000);

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }
}
