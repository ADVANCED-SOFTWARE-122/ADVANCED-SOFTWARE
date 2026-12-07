using FluentValidation;
using FluentValidation.Results;
using Moq;
using Qaryati.Application.Imports;
using Qaryati.Contracts.DTO.Requests.Imports;
using Xunit;

namespace Qaryati.Application.UnitTests.Imports;

public class ImportValidationPipelineTests
{
    private readonly Mock<IValidator<VillageImportRequest>> _validatorMock;
    private readonly ImportValidationPipeline<VillageImportRequest> _pipeline;

    public ImportValidationPipelineTests()
    {
        _validatorMock = new Mock<IValidator<VillageImportRequest>>();
        _pipeline = new ImportValidationPipeline<VillageImportRequest>(_validatorMock.Object);
    }

    private VillageImportRequest CreateValidRequest()
    {
        return new VillageImportRequest
        {
            Name = "Nablus",
            Slug = "nablus",
            Governorate = "Nablus",
            Description = "Village description"
        };
    }

    [Fact]
    public async Task ValidateAsync_ValidRecord_ShouldReturnNoErrors()
    {
        var request = CreateValidRequest();
        var row = new ImportRow<VillageImportRequest>(1, request);

        _validatorMock.Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult());

        var result = await _pipeline.ValidateAsync(row);

        Assert.Empty(result);
    }

    [Fact]
    public async Task ValidateAsync_RecordWithParsingError_ShouldReturnError()
    {
        var row = new ImportRow<VillageImportRequest>(2, null, "Invalid CSV record.");

        var result = await _pipeline.ValidateAsync(row);

        var error = Assert.Single(result);
        Assert.Equal(2, error.Row);
        Assert.Equal("Record", error.Field);
        Assert.Equal("Invalid CSV record.", error.Message);
    }

    [Fact]
    public async Task ValidateAsync_NullRecord_ShouldReturnEmptyRecordError()
    {
        var row = new ImportRow<VillageImportRequest>(3, null);

        var result = await _pipeline.ValidateAsync(row);

        var error = Assert.Single(result);
        Assert.Equal(3, error.Row);
        Assert.Equal("Record", error.Field);
        Assert.Equal("Record is empty.", error.Message);
    }

    [Fact]
    public async Task ValidateAsync_RecordWithDataAndParsingError_ShouldReturnParsingError()
    {
        var request = CreateValidRequest();
        var row = new ImportRow<VillageImportRequest>(4, request, "Invalid record.");

        var result = await _pipeline.ValidateAsync(row);

        var error = Assert.Single(result);
        Assert.Equal(4, error.Row);
        Assert.Equal("Record", error.Field);
        Assert.Equal("Invalid record.", error.Message);
    }

    [Fact]
    public async Task ValidateAsync_RecordWithOneValidationError_ShouldReturnError()
    {
        var request = CreateValidRequest();
        request.Name = "";
        var row = new ImportRow<VillageImportRequest>(5, request);

        var failures = new List<ValidationFailure>
        {
            new ValidationFailure(nameof(request.Name), "Name is required.")
        };

        _validatorMock.Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult(failures));

        var result = await _pipeline.ValidateAsync(row);

        var error = Assert.Single(result);
        Assert.Equal(5, error.Row);
        Assert.Equal(nameof(request.Name), error.Field);
        Assert.Equal("Name is required.", error.Message);
    }

    [Fact]
    public async Task ValidateAsync_RecordWithMultipleValidationErrors_ShouldReturnAllErrors()
    {
        var request = CreateValidRequest();
        request.Name = "";
        request.Slug = "";
        request.Governorate = "";

        var row = new ImportRow<VillageImportRequest>(6, request);

        var failures = new List<ValidationFailure>
        {
            new ValidationFailure(nameof(request.Name), "Name is required."),
            new ValidationFailure(nameof(request.Slug), "Slug is required."),
            new ValidationFailure(nameof(request.Governorate), "Governorate is required.")
        };

        _validatorMock.Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult(failures));

        var result = await _pipeline.ValidateAsync(row);

        Assert.Equal(3, result.Count);
        Assert.All(result, x => Assert.Equal(6, x.Row));
        Assert.Contains(result, x => x.Field == nameof(request.Name) && x.Message == "Name is required.");
        Assert.Contains(result, x => x.Field == nameof(request.Slug) && x.Message == "Slug is required.");
        Assert.Contains(result, x => x.Field == nameof(request.Governorate) && x.Message == "Governorate is required.");
    }

    [Fact]
    public async Task ValidateAsync_InvalidRecord_ShouldNotCallValidator()
    {
        var row = new ImportRow<VillageImportRequest>(7, null, "Invalid record.");

        await _pipeline.ValidateAsync(row);

        _validatorMock.Verify(x => x.ValidateAsync(It.IsAny<VillageImportRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ValidateAsync_ValidRecord_ShouldCallValidatorOnce()
    {
        var request = CreateValidRequest();
        var row = new ImportRow<VillageImportRequest>(8, request);

        _validatorMock.Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult());

        await _pipeline.ValidateAsync(row);

        _validatorMock.Verify(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ValidateAsync_CancellationToken_ShouldPassTokenToValidator()
    {
        var request = CreateValidRequest();
        var row = new ImportRow<VillageImportRequest>(9, request);

        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        _validatorMock.Setup(x => x.ValidateAsync(request, cancellationToken)).ReturnsAsync(new ValidationResult());

        await _pipeline.ValidateAsync(row, cancellationToken);

        _validatorMock.Verify(x => x.ValidateAsync(request, cancellationToken), Times.Once);
    }
}
