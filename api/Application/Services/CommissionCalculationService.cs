using FCamara.CommissionCalculator.Application.DTOs;
using FCamara.CommissionCalculator.Domain.Entities;
using FCamara.CommissionCalculator.Domain.ValueObjects;

namespace FCamara.CommissionCalculator.Application.Services;

public class CommissionCalculationService : ICommissionCalculationService
{
    public Task<CommissionCalculationResponse> CalculateCommissionAsync(CommissionCalculationRequest request)
    {
        var calculation = new CommissionCalculation(
            new SalesCount(request.LocalSalesCount),
            new SalesCount(request.ForeignSalesCount),
            new Money(request.AverageSaleAmount)
        );

        var commissionDifference = calculation.FCamaraCommissionAmount - calculation.CompetitorCommissionAmount;
        var competitiveAdvantage = calculation.CompetitorCommissionAmount > 0 
            ? (commissionDifference / calculation.CompetitorCommissionAmount) * 100 
            : 0;

        var response = new CommissionCalculationResponse
        {
            FCamaraCommissionAmount = calculation.FCamaraCommissionAmount,
            CompetitorCommissionAmount = calculation.CompetitorCommissionAmount,
            CommissionDifference = commissionDifference,
            CompetitiveAdvantage = Math.Round(competitiveAdvantage, 2)
        };

        return Task.FromResult(response);
    }
}