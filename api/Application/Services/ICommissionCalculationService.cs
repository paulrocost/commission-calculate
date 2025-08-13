using FCamara.CommissionCalculator.Application.DTOs;

namespace FCamara.CommissionCalculator.Application.Services;

public interface ICommissionCalculationService
{
    Task<CommissionCalculationResponse> CalculateCommissionAsync(CommissionCalculationRequest request);
}