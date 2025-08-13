using FCamara.CommissionCalculator.Domain.Entities;
using FCamara.CommissionCalculator.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace FCamara.CommissionCalculator.Tests.Domain.Entities;

public class CommissionCalculationTests
{
    [Fact]
    public void Constructor_WithValidInputs_ShouldCreateCommissionCalculation()
    {
        // Arrange
        var localSalesCount = new SalesCount(10);
        var foreignSalesCount = new SalesCount(5);
        var averageSaleAmount = new Money(100);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert
        calculation.LocalSalesCount.Should().Be(localSalesCount);
        calculation.ForeignSalesCount.Should().Be(foreignSalesCount);
        calculation.AverageSaleAmount.Should().Be(averageSaleAmount);
    }

    [Fact]
    public void Constructor_ShouldCalculateCommissionsAutomatically()
    {
        // Arrange
        var localSalesCount = new SalesCount(10);
        var foreignSalesCount = new SalesCount(5);
        var averageSaleAmount = new Money(100);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert
        calculation.FCamaraCommissionAmount.Should().NotBeNull();
        calculation.CompetitorCommissionAmount.Should().NotBeNull();
        calculation.FCamaraCommissionAmount.Amount.Should().BeGreaterThan(0);
        calculation.CompetitorCommissionAmount.Amount.Should().BeGreaterThan(0);
    }

    [Fact]
    public void FCamaraCommission_WithExample_ShouldCalculateCorrectly()
    {
        // Arrange - Example from README
        // Local Sales: 10, Foreign Sales: 10, Average: £100
        // FCamara: (20% * 10 * 100) + (35% * 10 * 100) = 200 + 350 = 550
        var localSalesCount = new SalesCount(10);
        var foreignSalesCount = new SalesCount(10);
        var averageSaleAmount = new Money(100);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert
        calculation.FCamaraCommissionAmount.Amount.Should().Be(550);
    }

    [Fact]
    public void CompetitorCommission_WithExample_ShouldCalculateCorrectly()
    {
        // Arrange - Example from README
        // Local Sales: 10, Foreign Sales: 10, Average: £100
        // Competitor: (2% * 10 * 100) + (7.55% * 10 * 100) = 20 + 75.5 = 95.5
        var localSalesCount = new SalesCount(10);
        var foreignSalesCount = new SalesCount(10);
        var averageSaleAmount = new Money(100);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert
        calculation.CompetitorCommissionAmount.Amount.Should().Be(95.5m);
    }

    [Theory]
    [InlineData(5, 0, 50, 50)]   // Only local sales: 20% * 5 * 50 = 50
    [InlineData(0, 3, 100, 105)] // Only foreign sales: 35% * 3 * 100 = 105
    [InlineData(1, 1, 200, 110)] // Mixed: (20% * 1 * 200) + (35% * 1 * 200) = 40 + 70 = 110
    public void FCamaraCommission_WithVariousInputs_ShouldCalculateCorrectly(
        int localSales, int foreignSales, decimal averageAmount, decimal expectedCommission)
    {
        // Arrange
        var localSalesCount = new SalesCount(localSales);
        var foreignSalesCount = new SalesCount(foreignSales);
        var averageSaleAmount = new Money(averageAmount);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert
        calculation.FCamaraCommissionAmount.Amount.Should().Be(expectedCommission);
    }

    [Theory]
    [InlineData(5, 0, 50, 5)]      // Only local sales: 2% * 5 * 50 = 5
    [InlineData(0, 3, 100, 22.65)] // Only foreign sales: 7.55% * 3 * 100 = 22.65
    [InlineData(1, 1, 200, 19.10)] // Mixed: (2% * 1 * 200) + (7.55% * 1 * 200) = 4 + 15.10 = 19.10
    public void CompetitorCommission_WithVariousInputs_ShouldCalculateCorrectly(
        int localSales, int foreignSales, decimal averageAmount, decimal expectedCommission)
    {
        // Arrange
        var localSalesCount = new SalesCount(localSales);
        var foreignSalesCount = new SalesCount(foreignSales);
        var averageSaleAmount = new Money(averageAmount);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert
        calculation.CompetitorCommissionAmount.Amount.Should().Be(expectedCommission);
    }

    [Fact]
    public void Constructor_WithZeroSales_ShouldCalculateZeroCommissions()
    {
        // Arrange
        var localSalesCount = new SalesCount(0);
        var foreignSalesCount = new SalesCount(0);
        var averageSaleAmount = new Money(100);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert
        calculation.FCamaraCommissionAmount.Amount.Should().Be(0);
        calculation.CompetitorCommissionAmount.Amount.Should().Be(0);
    }

    [Fact]
    public void Constructor_WithZeroAverageAmount_ShouldCalculateZeroCommissions()
    {
        // Arrange
        var localSalesCount = new SalesCount(10);
        var foreignSalesCount = new SalesCount(5);
        var averageSaleAmount = new Money(0);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert
        calculation.FCamaraCommissionAmount.Amount.Should().Be(0);
        calculation.CompetitorCommissionAmount.Amount.Should().Be(0);
    }

    [Fact]
    public void FCamaraCommission_ShouldAlwaysBeHigherThanCompetitor_WithPositiveInputs()
    {
        // Arrange
        var localSalesCount = new SalesCount(5);
        var foreignSalesCount = new SalesCount(3);
        var averageSaleAmount = new Money(150);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert
        calculation.FCamaraCommissionAmount.Amount.Should().BeGreaterThan(calculation.CompetitorCommissionAmount.Amount);
    }

    [Fact]
    public void CommissionRates_ShouldFollowBusinessRules()
    {
        // Arrange
        var localSalesCount = new SalesCount(1);
        var foreignSalesCount = new SalesCount(0);
        var averageSaleAmount = new Money(100);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert - FCamara local rate (20%) should be 10 times higher than competitor (2%)
        var fcamaraLocalCommission = calculation.FCamaraCommissionAmount.Amount;
        var competitorLocalCommission = calculation.CompetitorCommissionAmount.Amount;
        
        fcamaraLocalCommission.Should().Be(competitorLocalCommission * 10);
    }

    [Fact]
    public void ForeignSalesCommission_ShouldFollowBusinessRules()
    {
        // Arrange
        var localSalesCount = new SalesCount(0);
        var foreignSalesCount = new SalesCount(1);
        var averageSaleAmount = new Money(100);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert - Verify foreign commission rates
        var fcamaraForeignCommission = calculation.FCamaraCommissionAmount.Amount; // 35%
        var competitorForeignCommission = calculation.CompetitorCommissionAmount.Amount; // 7.55%
        
        fcamaraForeignCommission.Should().Be(35);
        competitorForeignCommission.Should().Be(7.55m);
    }

    [Fact]
    public void Constructor_WithDecimalValues_ShouldHandlePrecisionCorrectly()
    {
        // Arrange
        var localSalesCount = new SalesCount(3);
        var foreignSalesCount = new SalesCount(2);
        var averageSaleAmount = new Money(99.99m);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert
        var expectedFCamara = (3 * 99.99m * 0.20m) + (2 * 99.99m * 0.35m);
        var expectedCompetitor = (3 * 99.99m * 0.02m) + (2 * 99.99m * 0.0755m);
        
        calculation.FCamaraCommissionAmount.Amount.Should().BeApproximately(expectedFCamara, 0.01m);
        calculation.CompetitorCommissionAmount.Amount.Should().BeApproximately(expectedCompetitor, 0.01m);
    }

    [Fact]
    public void Properties_ShouldBeReadOnly()
    {
        // Arrange
        var localSalesCount = new SalesCount(10);
        var foreignSalesCount = new SalesCount(5);
        var averageSaleAmount = new Money(100);

        // Act
        var calculation = new CommissionCalculation(localSalesCount, foreignSalesCount, averageSaleAmount);

        // Assert - Verify properties have private setters (they have public getters but private setters)
        var type = typeof(CommissionCalculation);
        
        type.GetProperty(nameof(calculation.LocalSalesCount))?.SetMethod?.IsPrivate.Should().BeTrue();
        type.GetProperty(nameof(calculation.ForeignSalesCount))?.SetMethod?.IsPrivate.Should().BeTrue();
        type.GetProperty(nameof(calculation.AverageSaleAmount))?.SetMethod?.IsPrivate.Should().BeTrue();
        type.GetProperty(nameof(calculation.FCamaraCommissionAmount))?.SetMethod?.IsPrivate.Should().BeTrue();
        type.GetProperty(nameof(calculation.CompetitorCommissionAmount))?.SetMethod?.IsPrivate.Should().BeTrue();
    }
}