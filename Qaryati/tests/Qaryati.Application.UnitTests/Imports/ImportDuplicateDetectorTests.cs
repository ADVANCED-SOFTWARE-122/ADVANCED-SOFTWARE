using Qaryati.Application.Imports;
using Xunit;

namespace Qaryati.Application.UnitTests.Imports;

public class ImportDuplicateDetectorTests
{
    private readonly ImportDuplicateDetector _detector;

    public ImportDuplicateDetectorTests()
    {
        _detector = new ImportDuplicateDetector();
    }

    [Fact]
    public void IsVillageDuplicate_NewSlug_ShouldReturnFalse()
    {
        var result = _detector.IsVillageDuplicate("nablus");

        Assert.False(result);
    }

    [Fact]
    public void IsVillageDuplicate_ExistingSlug_ShouldReturnTrue()
    {
        _detector.IsVillageDuplicate("nablus");

        var result = _detector.IsVillageDuplicate("nablus");

        Assert.True(result);
    }

    [Fact]
    public void IsVillageDuplicate_DifferentSlugs_ShouldReturnFalse()
    {
        _detector.IsVillageDuplicate("nablus");

        var result = _detector.IsVillageDuplicate("ramallah");

        Assert.False(result);
    }

    [Theory]
    [InlineData("NABLUS")]
    [InlineData("Nablus")]
    [InlineData("NaBlUs")]
    public void IsVillageDuplicate_DifferentCase_ShouldReturnTrue(string slug)
    {
        _detector.IsVillageDuplicate("nablus");

        var result = _detector.IsVillageDuplicate(slug);

        Assert.True(result);
    }

    [Theory]
    [InlineData(" nablus")]
    [InlineData("nablus ")]
    [InlineData(" nablus ")]
    public void IsVillageDuplicate_SlugWithSpaces_ShouldReturnTrue(string slug)
    {
        _detector.IsVillageDuplicate("nablus");

        var result = _detector.IsVillageDuplicate(slug);

        Assert.True(result);
    }

    [Fact]
    public void IsVillageDuplicate_FirstSlugWithSpaces_ShouldReturnTrueOnDuplicate()
    {
        _detector.IsVillageDuplicate(" nablus ");

        var result = _detector.IsVillageDuplicate("nablus");

        Assert.True(result);
    }

    [Fact]
    public void IsVillageDuplicate_RepeatedSlug_ShouldReturnTrueEveryTime()
    {
        Assert.False(_detector.IsVillageDuplicate("nablus"));
        Assert.True(_detector.IsVillageDuplicate("nablus"));
        Assert.True(_detector.IsVillageDuplicate("nablus"));
    }

    [Fact]
    public void IsPopulationDuplicate_NewRecord_ShouldReturnFalse()
    {
        var result = _detector.IsPopulationDuplicate(1, 2020);

        Assert.False(result);
    }

    [Fact]
    public void IsPopulationDuplicate_ExistingRecord_ShouldReturnTrue()
    {
        _detector.IsPopulationDuplicate(1, 2020);

        var result = _detector.IsPopulationDuplicate(1, 2020);

        Assert.True(result);
    }

    [Fact]
    public void IsPopulationDuplicate_SameVillageDifferentYear_ShouldReturnFalse()
    {
        _detector.IsPopulationDuplicate(1, 2020);

        var result = _detector.IsPopulationDuplicate(1, 2021);

        Assert.False(result);
    }

    [Fact]
    public void IsPopulationDuplicate_DifferentVillageSameYear_ShouldReturnFalse()
    {
        _detector.IsPopulationDuplicate(1, 2020);

        var result = _detector.IsPopulationDuplicate(2, 2020);

        Assert.False(result);
    }

    [Fact]
    public void IsPopulationDuplicate_DifferentVillageAndYear_ShouldReturnFalse()
    {
        _detector.IsPopulationDuplicate(1, 2020);

        var result = _detector.IsPopulationDuplicate(2, 2021);

        Assert.False(result);
    }

    [Fact]
    public void IsPopulationDuplicate_RepeatedRecord_ShouldReturnTrueEveryTime()
    {
        Assert.False(_detector.IsPopulationDuplicate(1, 2020));
        Assert.True(_detector.IsPopulationDuplicate(1, 2020));
        Assert.True(_detector.IsPopulationDuplicate(1, 2020));
    }

    [Fact]
    public void DuplicateDetector_NewInstance_ShouldNotContainPreviousRecords()
    {
        _detector.IsVillageDuplicate("nablus");
        _detector.IsPopulationDuplicate(1, 2020);

        var newDetector = new ImportDuplicateDetector();

        Assert.False(newDetector.IsVillageDuplicate("nablus"));
        Assert.False(newDetector.IsPopulationDuplicate(1, 2020));
    }
}
