using FCamara.CommissionCalculator.Controllers;
using FCamara.CommissionCalculator.Application.DTOs;
using FCamara.CommissionCalculator.Application.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace FCamara.CommissionCalculator.Tests.Controllers;

public class CommissionControllerTests
{
    private readonly Mock<ICommissionCalculationService> _mockService;
    private readonly Mock<ILogger<CommissionController>> _mockLogger;
    private readonly CommissionController _controller;

    public CommissionControllerTests()
    {
        _mockService = new Mock<ICommissionCalculationService>();
        _mockLogger = new Mock<ILogger<CommissionController>>();
        _controller = new CommissionController(_mockService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task CalculateAsync_WithValidRequest_ShouldReturnOkResult()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 10,
            ForeignSalesCount = 5,
            AverageSaleAmount = 100m
        };

        var expectedResponse = new CommissionCalculationResponse
        {
            FCamaraCommissionAmount = 375m,
            CompetitorCommissionAmount = 57.75m,
            CommissionDifference = 317.25m,
            CompetitiveAdvantage = 549.35m
        };

        _mockService.Setup(s => s.CalculateCommissionAsync(request))
                   .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.CalculateAsync(request);

        // Assert
        result.Should().BeOfType<ActionResult<CommissionCalculationResponse>>();
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(expectedResponse);
        
        _mockService.Verify(s => s.CalculateCommissionAsync(request), Times.Once);
    }

    [Fact]
    public async Task CalculateAsync_WithValidRequest_ShouldLogInformation()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 10,
            ForeignSalesCount = 5,
            AverageSaleAmount = 100m
        };

        var response = new CommissionCalculationResponse
        {
            FCamaraCommissionAmount = 375m,
            CompetitorCommissionAmount = 57.75m,
            CommissionDifference = 317.25m,
            CompetitiveAdvantage = 549.35m
        };

        _mockService.Setup(s => s.CalculateCommissionAsync(It.IsAny<CommissionCalculationRequest>()))
                   .ReturnsAsync(response);

        // Act
        await _controller.CalculateAsync(request);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Calculating commission")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);

        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Commission calculated successfully")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task CalculateAsync_WithArgumentException_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = -1,
            ForeignSalesCount = 5,
            AverageSaleAmount = 100m
        };

        var exceptionMessage = "Sales count cannot be negative";
        _mockService.Setup(s => s.CalculateCommissionAsync(request))
                   .ThrowsAsync(new ArgumentException(exceptionMessage));

        // Act
        var result = await _controller.CalculateAsync(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeEquivalentTo(new { error = exceptionMessage });
    }

    [Fact]
    public async Task CalculateAsync_WithArgumentException_ShouldLogWarning()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = -1,
            ForeignSalesCount = 5,
            AverageSaleAmount = 100m
        };

        var exception = new ArgumentException("Sales count cannot be negative");
        _mockService.Setup(s => s.CalculateCommissionAsync(request))
                   .ThrowsAsync(exception);

        // Act
        await _controller.CalculateAsync(request);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Invalid request parameters")),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task CalculateAsync_WithUnexpectedException_ShouldReturnInternalServerError()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 10,
            ForeignSalesCount = 5,
            AverageSaleAmount = 100m
        };

        var exception = new InvalidOperationException("Unexpected error");
        _mockService.Setup(s => s.CalculateCommissionAsync(request))
                   .ThrowsAsync(exception);

        // Act
        var result = await _controller.CalculateAsync(request);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
        objectResult.Value.Should().BeEquivalentTo(new { error = "An unexpected error occurred" });
    }

    [Fact]
    public async Task CalculateAsync_WithUnexpectedException_ShouldLogError()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 10,
            ForeignSalesCount = 5,
            AverageSaleAmount = 100m
        };

        var exception = new InvalidOperationException("Unexpected error");
        _mockService.Setup(s => s.CalculateCommissionAsync(request))
                   .ThrowsAsync(exception);

        // Act
        await _controller.CalculateAsync(request);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Unexpected error during commission calculation")),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task CalculateAsync_WithZeroValues_ShouldReturnValidResponse()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 0,
            ForeignSalesCount = 0,
            AverageSaleAmount = 0m
        };

        var expectedResponse = new CommissionCalculationResponse
        {
            FCamaraCommissionAmount = 0m,
            CompetitorCommissionAmount = 0m,
            CommissionDifference = 0m,
            CompetitiveAdvantage = 0m
        };

        _mockService.Setup(s => s.CalculateCommissionAsync(request))
                   .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.CalculateAsync(request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(expectedResponse);
    }

    [Theory]
    [InlineData(1, 1, 100)]
    [InlineData(10, 0, 50)]
    [InlineData(0, 5, 200)]
    [InlineData(100, 50, 25.99)]
    public async Task CalculateAsync_WithVariousValidInputs_ShouldReturnOkResult(
        int localSales, int foreignSales, decimal averageAmount)
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = localSales,
            ForeignSalesCount = foreignSales,
            AverageSaleAmount = averageAmount
        };

        var response = new CommissionCalculationResponse
        {
            FCamaraCommissionAmount = 100m,
            CompetitorCommissionAmount = 20m,
            CommissionDifference = 80m,
            CompetitiveAdvantage = 400m
        };

        _mockService.Setup(s => s.CalculateCommissionAsync(request))
                   .ReturnsAsync(response);

        // Act
        var result = await _controller.CalculateAsync(request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        _mockService.Verify(s => s.CalculateCommissionAsync(request), Times.Once);
    }

    [Fact]
    public void Controller_ShouldHaveCorrectRouteAttribute()
    {
        // Arrange & Act
        var controllerType = typeof(CommissionController);
        var routeAttribute = controllerType.GetCustomAttributes(typeof(RouteAttribute), false)
                                          .FirstOrDefault() as RouteAttribute;

        // Assert
        routeAttribute.Should().NotBeNull();
        routeAttribute!.Template.Should().Be("api/[controller]");
    }

    [Fact]
    public void Controller_ShouldHaveApiControllerAttribute()
    {
        // Arrange & Act
        var controllerType = typeof(CommissionController);
        var hasApiControllerAttribute = controllerType.GetCustomAttributes(typeof(ApiControllerAttribute), false).Any();

        // Assert
        hasApiControllerAttribute.Should().BeTrue();
    }

    [Fact]
    public void CalculateAsync_ShouldHaveCorrectHttpPostAttribute()
    {
        // Arrange & Act
        var method = typeof(CommissionController).GetMethod(nameof(CommissionController.CalculateAsync));
        var httpPostAttribute = method?.GetCustomAttributes(typeof(HttpPostAttribute), false)
                                       .FirstOrDefault() as HttpPostAttribute;

        // Assert
        httpPostAttribute.Should().NotBeNull();
        httpPostAttribute!.Template.Should().Be("calculate");
    }

    [Fact]
    public void CalculateAsync_ShouldHaveCorrectProducesResponseTypeAttributes()
    {
        // Arrange & Act
        var method = typeof(CommissionController).GetMethod(nameof(CommissionController.CalculateAsync));
        var producesAttributes = method?.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), false)
                                        .Cast<ProducesResponseTypeAttribute>()
                                        .ToList();

        // Assert
        producesAttributes.Should().NotBeNullOrEmpty();
        producesAttributes.Should().HaveCount(3);

        producesAttributes.Should().Contain(attr => attr.StatusCode == 200 && 
                                                   attr.Type == typeof(CommissionCalculationResponse));
        producesAttributes.Should().Contain(attr => attr.StatusCode == 400);
        producesAttributes.Should().Contain(attr => attr.StatusCode == 500);
    }

    [Fact]
    public async Task CalculateAsync_ServiceThrowsNull_ShouldHandleGracefully()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 10,
            ForeignSalesCount = 5,
            AverageSaleAmount = 100m
        };

        _mockService.Setup(s => s.CalculateCommissionAsync(request))
                   .ReturnsAsync((CommissionCalculationResponse)null!);

        // Act
        var result = await _controller.CalculateAsync(request);

        // Assert - Should throw NullReferenceException which gets caught and returns 500
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
        objectResult.Value.Should().BeEquivalentTo(new { error = "An unexpected error occurred" });
    }
}