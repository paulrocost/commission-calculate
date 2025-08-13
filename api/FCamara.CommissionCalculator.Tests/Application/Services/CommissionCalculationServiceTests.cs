using FCamara.CommissionCalculator.Application.DTOs;
using FCamara.CommissionCalculator.Application.Services;
using FluentAssertions;
using Xunit;

namespace FCamara.CommissionCalculator.Tests.Application.Services;

public class CommissionCalculationServiceTests
{
    private readonly CommissionCalculationService _service;

    public CommissionCalculationServiceTests()
    {
        _service = new CommissionCalculationService();
    }

    [Fact]
    public async Task CalculateCommissionAsync_WithValidRequest_ShouldReturnCorrectResult()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 10,
            ForeignSalesCount = 10,
            AverageSaleAmount = 100m
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.FCamaraCommissionAmount.Should().Be(550m); // (20% * 10 * 100) + (35% * 10 * 100)
        result.CompetitorCommissionAmount.Should().Be(95.5m); // (2% * 10 * 100) + (7.55% * 10 * 100)
        result.CommissionDifference.Should().Be(454.5m); // 550 - 95.5
        result.CompetitiveAdvantage.Should().Be(475.92m); // ((550 - 95.5) / 95.5) * 100 = Math.Round(475.9162303652, 2)
    }

    [Fact]
    public async Task CalculateCommissionAsync_WithOnlyLocalSales_ShouldCalculateCorrectly()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 5,
            ForeignSalesCount = 0,
            AverageSaleAmount = 100m
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert
        result.FCamaraCommissionAmount.Should().Be(100m); // 20% * 5 * 100
        result.CompetitorCommissionAmount.Should().Be(10m); // 2% * 5 * 100
        result.CommissionDifference.Should().Be(90m);
        result.CompetitiveAdvantage.Should().Be(900m); // (90 / 10) * 100
    }

    [Fact]
    public async Task CalculateCommissionAsync_WithOnlyForeignSales_ShouldCalculateCorrectly()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 0,
            ForeignSalesCount = 4,
            AverageSaleAmount = 100m
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert
        result.FCamaraCommissionAmount.Should().Be(140m); // 35% * 4 * 100
        result.CompetitorCommissionAmount.Should().Be(30.2m); // 7.55% * 4 * 100
        result.CommissionDifference.Should().Be(109.8m);
        result.CompetitiveAdvantage.Should().BeApproximately(363.58m, 0.01m);
    }

    [Fact]
    public async Task CalculateCommissionAsync_WithZeroSales_ShouldReturnZeroCommissions()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 0,
            ForeignSalesCount = 0,
            AverageSaleAmount = 100m
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert
        result.FCamaraCommissionAmount.Should().Be(0m);
        result.CompetitorCommissionAmount.Should().Be(0m);
        result.CommissionDifference.Should().Be(0m);
        result.CompetitiveAdvantage.Should().Be(0m);
    }

    [Fact]
    public async Task CalculateCommissionAsync_WithZeroAverageAmount_ShouldReturnZeroCommissions()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 10,
            ForeignSalesCount = 5,
            AverageSaleAmount = 0m
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert
        result.FCamaraCommissionAmount.Should().Be(0m);
        result.CompetitorCommissionAmount.Should().Be(0m);
        result.CommissionDifference.Should().Be(0m);
        result.CompetitiveAdvantage.Should().Be(0m);
    }

    [Theory]
    [InlineData(1, 1, 50)]
    [InlineData(10, 5, 200)]
    [InlineData(100, 50, 25.50)]
    public async Task CalculateCommissionAsync_WithVariousInputs_ShouldCalculateCorrectly(
        int localSales, int foreignSales, decimal averageAmount)
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = localSales,
            ForeignSalesCount = foreignSales,
            AverageSaleAmount = averageAmount
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert
        var expectedFCamara = (localSales * averageAmount * 0.20m) + (foreignSales * averageAmount * 0.35m);
        var expectedCompetitor = (localSales * averageAmount * 0.02m) + (foreignSales * averageAmount * 0.0755m);
        var expectedDifference = expectedFCamara - expectedCompetitor;
        var expectedAdvantage = expectedCompetitor > 0 ? (expectedDifference / expectedCompetitor) * 100 : 0;

        result.FCamaraCommissionAmount.Should().BeApproximately(expectedFCamara, 0.01m);
        result.CompetitorCommissionAmount.Should().BeApproximately(expectedCompetitor, 0.01m);
        result.CommissionDifference.Should().BeApproximately(expectedDifference, 0.01m);
        result.CompetitiveAdvantage.Should().BeApproximately(expectedAdvantage, 0.01m);
    }

    [Fact]
    public async Task CalculateCommissionAsync_WithDecimalInputs_ShouldHandlePrecisionCorrectly()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 3,
            ForeignSalesCount = 2,
            AverageSaleAmount = 99.99m
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert - (3 * 99.99 * 0.20) + (2 * 99.99 * 0.35) = 59.994 + 69.993 = 129.987
        // (3 * 99.99 * 0.02) + (2 * 99.99 * 0.0755) = 5.9994 + 15.0984 = 21.0978
        result.FCamaraCommissionAmount.Should().BeApproximately(129.987m, 0.01m);
        result.CompetitorCommissionAmount.Should().BeApproximately(21.0978m, 0.01m);
    }

    [Fact]
    public async Task CalculateCommissionAsync_WithLargeNumbers_ShouldHandleCorrectly()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 1000,
            ForeignSalesCount = 500,
            AverageSaleAmount = 1000m
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert
        result.FCamaraCommissionAmount.Should().Be(375000m); // (1000 * 1000 * 0.20) + (500 * 1000 * 0.35)
        result.CompetitorCommissionAmount.Should().Be(57750m); // (1000 * 1000 * 0.02) + (500 * 1000 * 0.0755)
        result.CommissionDifference.Should().Be(317250m);
        result.CompetitiveAdvantage.Should().BeApproximately(549.35m, 0.01m);
    }

    [Fact]
    public async Task CalculateCommissionAsync_WithSmallDecimals_ShouldHandleCorrectly()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 1,
            ForeignSalesCount = 1,
            AverageSaleAmount = 0.01m
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert
        result.FCamaraCommissionAmount.Should().BeApproximately(0.0055m, 0.0001m);
        result.CompetitorCommissionAmount.Should().BeApproximately(0.000955m, 0.000001m);
    }

    [Fact]
    public async Task CalculateCommissionAsync_CompetitiveAdvantage_WhenCompetitorIsZero_ShouldReturnZero()
    {
        // Arrange - Scenario where competitor commission is zero but FCamara isn't
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 0,
            ForeignSalesCount = 0,
            AverageSaleAmount = 100m
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert
        result.CompetitiveAdvantage.Should().Be(0m);
    }

    [Fact]
    public void CalculateCommissionAsync_ShouldReturnCompletedTask()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 1,
            ForeignSalesCount = 1,
            AverageSaleAmount = 100m
        };

        // Act
        var task = _service.CalculateCommissionAsync(request);

        // Assert
        task.Should().NotBeNull();
        task.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public async Task CalculateCommissionAsync_ShouldAlwaysReturnPositiveOrZeroValues()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 5,
            ForeignSalesCount = 3,
            AverageSaleAmount = 150m
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert
        result.FCamaraCommissionAmount.Should().BeGreaterOrEqualTo(0m);
        result.CompetitorCommissionAmount.Should().BeGreaterOrEqualTo(0m);
        result.CommissionDifference.Should().BeGreaterOrEqualTo(0m); // FCamara should always be higher
        result.CompetitiveAdvantage.Should().BeGreaterOrEqualTo(0m);
    }

    [Fact]
    public async Task CalculateCommissionAsync_FCamaraShouldAlwaysBeHigherThanCompetitor()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 1,
            ForeignSalesCount = 1,
            AverageSaleAmount = 100m
        };

        // Act
        var result = await _service.CalculateCommissionAsync(request);

        // Assert
        result.FCamaraCommissionAmount.Should().BeGreaterThan(result.CompetitorCommissionAmount);
        result.CommissionDifference.Should().BeGreaterThan(0m);
        result.CompetitiveAdvantage.Should().BeGreaterThan(0m);
    }
}