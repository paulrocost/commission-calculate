using FCamara.CommissionCalculator.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace FCamara.CommissionCalculator.Tests.Domain.ValueObjects;

public class SalesCountTests
{
    [Fact]
    public void Constructor_WithValidCount_ShouldCreateSalesCountInstance()
    {
        // Arrange
        var count = 10;

        // Act
        var salesCount = new SalesCount(count);

        // Assert
        salesCount.Value.Should().Be(count);
    }

    [Fact]
    public void Constructor_WithZeroCount_ShouldCreateSalesCountInstance()
    {
        // Arrange
        var count = 0;

        // Act
        var salesCount = new SalesCount(count);

        // Assert
        salesCount.Value.Should().Be(0);
    }

    [Fact]
    public void Constructor_WithNegativeCount_ShouldThrowArgumentException()
    {
        // Arrange
        var count = -5;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => new SalesCount(count));
        exception.Message.Should().Contain("Sales count cannot be negative");
        exception.ParamName.Should().Be("value");
    }

    [Theory]
    [InlineData(10, 5, 15)]
    [InlineData(0, 10, 10)]
    [InlineData(1, 0, 1)]
    [InlineData(100, 50, 150)]
    public void AdditionLogic_WithValidSalesCount_ShouldReturnCorrectSum(int count1, int count2, int expected)
    {
        // Arrange
        var salesCount1 = new SalesCount(count1);
        var salesCount2 = new SalesCount(count2);

        // Act - Testing business logic that would add sales counts
        var result = new SalesCount(salesCount1.Value + salesCount2.Value);

        // Assert
        result.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData(10, 10, true)]
    [InlineData(0, 0, true)]
    [InlineData(10, 5, false)]
    [InlineData(5, 10, false)]
    public void Equals_WithSalesCount_ShouldReturnCorrectComparison(int count1, int count2, bool expected)
    {
        // Arrange
        var salesCount1 = new SalesCount(count1);
        var salesCount2 = new SalesCount(count2);

        // Act
        var result = salesCount1.Equals(salesCount2);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void ImplicitConversion_FromInt_ShouldCreateSalesCount()
    {
        // Arrange
        int count = 15;

        // Act
        SalesCount salesCount = count;

        // Assert
        salesCount.Value.Should().Be(count);
    }

    [Fact]
    public void ImplicitConversion_ToInt_ShouldReturnValue()
    {
        // Arrange
        var salesCount = new SalesCount(15);

        // Act
        int count = salesCount;

        // Assert
        count.Should().Be(15);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(1000)]
    [InlineData(int.MaxValue)]
    public void Constructor_WithEdgeCases_ShouldWork(int count)
    {
        // Act
        var salesCount = new SalesCount(count);

        // Assert
        salesCount.Value.Should().Be(count);
    }

    [Fact]
    public void AdditionLogic_WithZeroValues_ShouldReturnZero()
    {
        // Arrange
        var salesCount1 = new SalesCount(0);
        var salesCount2 = new SalesCount(0);

        // Act
        var result = new SalesCount(salesCount1.Value + salesCount2.Value);

        // Assert
        result.Value.Should().Be(0);
    }

    [Fact]
    public void AdditionLogic_ShouldBeCommutative()
    {
        // Arrange
        var salesCount1 = new SalesCount(10);
        var salesCount2 = new SalesCount(5);

        // Act
        var result1 = new SalesCount(salesCount1.Value + salesCount2.Value);
        var result2 = new SalesCount(salesCount2.Value + salesCount1.Value);

        // Assert
        result1.Value.Should().Be(result2.Value);
    }

    [Fact]
    public void Constructor_ShouldReturnNewInstance()
    {
        // Arrange
        var salesCount1 = new SalesCount(10);
        var salesCount2 = new SalesCount(5);

        // Act
        var result = new SalesCount(salesCount1.Value + salesCount2.Value);

        // Assert
        result.Should().NotBeSameAs(salesCount1);
        result.Should().NotBeSameAs(salesCount2);
    }
}