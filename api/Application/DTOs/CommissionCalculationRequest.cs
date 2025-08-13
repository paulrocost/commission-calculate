using System.ComponentModel.DataAnnotations;

namespace FCamara.CommissionCalculator.Application.DTOs;

public record CommissionCalculationRequest
{
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Local sales count must be non-negative")]
    public int LocalSalesCount { get; init; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Foreign sales count must be non-negative")]
    public int ForeignSalesCount { get; init; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Average sale amount must be greater than zero")]
    public decimal AverageSaleAmount { get; init; }
}