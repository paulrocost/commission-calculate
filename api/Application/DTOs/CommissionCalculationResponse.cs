namespace FCamara.CommissionCalculator.Application.DTOs;

public record CommissionCalculationResponse
{
    public decimal FCamaraCommissionAmount { get; init; }
    public decimal CompetitorCommissionAmount { get; init; }
    public decimal CommissionDifference { get; init; }
    public decimal CompetitiveAdvantage { get; init; }
}