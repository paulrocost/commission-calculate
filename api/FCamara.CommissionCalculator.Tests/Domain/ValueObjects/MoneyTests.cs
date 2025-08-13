using FCamara.CommissionCalculator.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace FCamara.CommissionCalculator.Tests.Domain.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Constructor_WithValidAmount_ShouldCreateMoneyInstance()
    {
        // Arrange
        var amount = 100.50m;

        // Act
        var money = new Money(amount);

        // Assert
        money.Amount.Should().Be(amount);
    }

    [Fact]
    public void Constructor_WithZeroAmount_ShouldCreateMoneyInstance()
    {
        // Arrange
        var amount = 0m;

        // Act
        var money = new Money(amount);

        // Assert
        money.Amount.Should().Be(0m);
    }

    [Fact]
    public void Constructor_WithNegativeAmount_ShouldThrowArgumentException()
    {
        // Arrange
        var amount = -10m;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => new Money(amount));
        exception.Message.Should().Contain("Amount cannot be negative");
        exception.ParamName.Should().Be("amount");
    }

    [Theory]
    [InlineData(100.50, 50.25, 150.75)]
    [InlineData(0, 100, 100)]
    [InlineData(10.99, 0.01, 11.00)]
    public void Add_WithValidMoney_ShouldReturnCorrectSum(decimal amount1, decimal amount2, decimal expected)
    {
        // Arrange
        var money1 = new Money(amount1);
        var money2 = new Money(amount2);

        // Act
        var result = money1 + money2;

        // Assert
        result.Amount.Should().Be(expected);
    }

    [Theory]
    [InlineData(100.50, 50.25, 50.25)]
    [InlineData(100, 0, 100)]
    [InlineData(11.00, 0.01, 10.99)]
    public void Subtract_WithValidMoney_ShouldReturnCorrectDifference(decimal amount1, decimal amount2, decimal expected)
    {
        // Arrange
        var money1 = new Money(amount1);
        var money2 = new Money(amount2);

        // Act
        var result = money1 - money2;

        // Assert
        result.Amount.Should().Be(expected);
    }

    [Theory]
    [InlineData(100, 1.5, 150)]
    [InlineData(50.50, 2, 101)]
    [InlineData(10, 0.2, 2)]
    public void Multiply_WithValidFactor_ShouldReturnCorrectProduct(decimal amount, decimal factor, decimal expected)
    {
        // Arrange
        var money = new Money(amount);

        // Act
        var result = money * factor;

        // Assert
        result.Amount.Should().Be(expected);
    }

    [Theory]
    [InlineData(100.50, 100.50, true)]
    [InlineData(0, 0, true)]
    [InlineData(100.50, 100.51, false)]
    [InlineData(10, 11, false)]
    public void Equals_WithMoney_ShouldReturnCorrectComparison(decimal amount1, decimal amount2, bool expected)
    {
        // Arrange
        var money1 = new Money(amount1);
        var money2 = new Money(amount2);

        // Act
        var result = money1.Equals(money2);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void ImplicitConversion_FromDecimal_ShouldCreateMoney()
    {
        // Arrange
        decimal amount = 100.50m;

        // Act
        Money money = amount;

        // Assert
        money.Amount.Should().Be(amount);
    }

    [Fact]
    public void ImplicitConversion_ToDecimal_ShouldReturnAmount()
    {
        // Arrange
        var money = new Money(100.50m);

        // Act
        decimal amount = money;

        // Assert
        amount.Should().Be(100.50m);
    }

    [Theory]
    [InlineData(100.50, 50.25)]
    [InlineData(0, 100)]
    public void AddOperator_WithMoney_ShouldReturnSum(decimal amount1, decimal amount2)
    {
        // Arrange
        var money1 = new Money(amount1);
        var money2 = new Money(amount2);
        var expected = amount1 + amount2;

        // Act
        var result = money1 + money2;

        // Assert
        result.Amount.Should().Be(expected);
    }

    [Theory]
    [InlineData(100.50, 50.25)]
    [InlineData(100, 0)]
    public void SubtractOperator_WithMoney_ShouldReturnDifference(decimal amount1, decimal amount2)
    {
        // Arrange
        var money1 = new Money(amount1);
        var money2 = new Money(amount2);
        var expected = amount1 - amount2;

        // Act
        var result = money1 - money2;

        // Assert
        result.Amount.Should().Be(expected);
    }

    [Theory]
    [InlineData(100, 1.5)]
    [InlineData(50.50, 2)]
    public void MultiplyOperator_WithFactor_ShouldReturnProduct(decimal amount, decimal factor)
    {
        // Arrange
        var money = new Money(amount);
        var expected = amount * factor;

        // Act
        var result = money * factor;

        // Assert
        result.Amount.Should().Be(expected);
    }

    [Fact]
    public void Subtract_ResultingInNegative_ShouldThrowArgumentException()
    {
        // Arrange
        var money1 = new Money(50);
        var money2 = new Money(100);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => money1 - money2);
    }

    [Fact]
    public void Multiply_WithNegativeFactor_ShouldThrowArgumentException()
    {
        // Arrange
        var money = new Money(100);
        var factor = -1.5m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => money * factor);
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(1000000.99)]
    [InlineData(999999999.99)]
    public void Constructor_WithEdgeCases_ShouldWork(decimal amount)
    {
        // Act
        var money = new Money(amount);

        // Assert
        money.Amount.Should().Be(amount);
    }
}