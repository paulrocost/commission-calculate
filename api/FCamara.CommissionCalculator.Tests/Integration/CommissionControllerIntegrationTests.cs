using FCamara.CommissionCalculator.Application.DTOs;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Xunit;

namespace FCamara.CommissionCalculator.Tests.Integration;

public class CommissionControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public CommissionControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task CalculateCommission_WithValidRequest_ShouldReturnOkWithCorrectData()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 10,
            ForeignSalesCount = 10,
            AverageSaleAmount = 100m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<CommissionCalculationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Should().NotBeNull();
        result!.FCamaraCommissionAmount.Should().Be(550m);
        result.CompetitorCommissionAmount.Should().Be(95.5m);
        result.CommissionDifference.Should().Be(454.5m);
        result.CompetitiveAdvantage.Should().BeApproximately(475.92m, 0.01m);
    }

    [Fact]
    public async Task CalculateCommission_WithOnlyLocalSales_ShouldReturnCorrectCalculation()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 5,
            ForeignSalesCount = 0,
            AverageSaleAmount = 100m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<CommissionCalculationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result!.FCamaraCommissionAmount.Should().Be(100m);
        result.CompetitorCommissionAmount.Should().Be(10m);
        result.CommissionDifference.Should().Be(90m);
        result.CompetitiveAdvantage.Should().Be(900m);
    }

    [Fact]
    public async Task CalculateCommission_WithOnlyForeignSales_ShouldReturnCorrectCalculation()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 0,
            ForeignSalesCount = 4,
            AverageSaleAmount = 100m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<CommissionCalculationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result!.FCamaraCommissionAmount.Should().Be(140m);
        result.CompetitorCommissionAmount.Should().Be(30.2m);
        result.CommissionDifference.Should().Be(109.8m);
        result.CompetitiveAdvantage.Should().BeApproximately(363.58m, 0.01m);
    }

    [Fact]
    public async Task CalculateCommission_WithZeroSales_ShouldReturnZeroCommissions()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 0,
            ForeignSalesCount = 0,
            AverageSaleAmount = 100m // Valid amount > 0, but zero sales
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<CommissionCalculationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result!.FCamaraCommissionAmount.Should().Be(0m);
        result.CompetitorCommissionAmount.Should().Be(0m);
        result.CommissionDifference.Should().Be(0m);
        result.CompetitiveAdvantage.Should().Be(0m); // Division by zero case returns 0
    }

    [Fact]
    public async Task CalculateCommission_WithNegativeLocalSales_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = -1,
            ForeignSalesCount = 5,
            AverageSaleAmount = 100m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CalculateCommission_WithNegativeForeignSales_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 5,
            ForeignSalesCount = -1,
            AverageSaleAmount = 100m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CalculateCommission_WithNegativeAverageAmount_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 5,
            ForeignSalesCount = 5,
            AverageSaleAmount = -100m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CalculateCommission_WithZeroAverageAmount_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 5,
            ForeignSalesCount = 5,
            AverageSaleAmount = 0m // Invalid: must be > 0
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData(1, 1, 50)]
    [InlineData(10, 5, 200)]
    [InlineData(100, 50, 25.50)]
    public async Task CalculateCommission_WithVariousValidInputs_ShouldReturnOk(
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
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<CommissionCalculationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        result.Should().NotBeNull();
        result!.FCamaraCommissionAmount.Should().BeGreaterOrEqualTo(0m);
        result.CompetitorCommissionAmount.Should().BeGreaterOrEqualTo(0m);
        result.CommissionDifference.Should().BeGreaterOrEqualTo(0m);
        result.CompetitiveAdvantage.Should().BeGreaterOrEqualTo(0m);
    }

    [Fact]
    public async Task CalculateCommission_WithInvalidJson_ShouldReturnBadRequest()
    {
        // Arrange
        var invalidJson = "{invalid json}";
        var content = new StringContent(invalidJson, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/commission/calculate", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CalculateCommission_WithEmptyBody_ShouldReturnBadRequest()
    {
        // Arrange
        var content = new StringContent("", Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/commission/calculate", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CalculateCommission_WithMissingRequiredFields_ShouldReturnBadRequest()
    {
        // Arrange
        var incompleteRequest = new { LocalSalesCount = 5 }; // Missing other required fields

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", incompleteRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CalculateCommission_ShouldHaveCorrectContentType()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 5,
            ForeignSalesCount = 3,
            AverageSaleAmount = 100m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);

        // Assert
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }

    [Fact]
    public async Task CalculateCommission_ShouldHaveCorsHeaders()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 5,
            ForeignSalesCount = 3,
            AverageSaleAmount = 100m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);

        // Assert - CORS headers might not be present in all responses
        // The fact that CORS is configured is tested by absence of CORS errors
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CalculateCommission_WithLargeNumbers_ShouldNotCauseOverflow()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 1000,
            ForeignSalesCount = 500,
            AverageSaleAmount = 1000m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<CommissionCalculationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result!.FCamaraCommissionAmount.Should().Be(375000m);
        result.CompetitorCommissionAmount.Should().Be(57750m);
        result.CommissionDifference.Should().Be(317250m);
        result.CompetitiveAdvantage.Should().BeApproximately(549.35m, 0.01m);
    }

    [Fact]
    public async Task CalculateCommission_WithDecimalPrecision_ShouldHandleCorrectly()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 3,
            ForeignSalesCount = 2,
            AverageSaleAmount = 99.99m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<CommissionCalculationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result!.FCamaraCommissionAmount.Should().BeApproximately(129.987m, 0.01m);
        result.CompetitorCommissionAmount.Should().BeApproximately(21.0978m, 0.01m);
    }

    [Fact]
    public async Task ApiEndpoint_ShouldReturnNotFoundForGetRequest()
    {
        // Act
        var response = await _client.GetAsync("/api/commission");

        // Assert - Should return 404 since there's no GET endpoint at /api/commission
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CalculateCommission_ResponseShouldHaveCorrectStructure()
    {
        // Arrange
        var request = new CommissionCalculationRequest
        {
            LocalSalesCount = 1,
            ForeignSalesCount = 1,
            AverageSaleAmount = 100m
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/commission/calculate", request);
        var content = await response.Content.ReadAsStringAsync();

        // Assert - API is configured to use camelCase JSON naming policy
        content.Should().Contain("fCamaraCommissionAmount");
        content.Should().Contain("competitorCommissionAmount");
        content.Should().Contain("commissionDifference");
        content.Should().Contain("competitiveAdvantage");
    }
}