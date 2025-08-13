using FCamara.CommissionCalculator.Domain.ValueObjects;

namespace FCamara.CommissionCalculator.Domain.Entities;

public class CommissionCalculation
{
    public SalesCount LocalSalesCount { get; private set; }
    public SalesCount ForeignSalesCount { get; private set; }
    public Money AverageSaleAmount { get; private set; }
    public Money FCamaraCommissionAmount { get; private set; }
    public Money CompetitorCommissionAmount { get; private set; }

    public CommissionCalculation(
        SalesCount localSalesCount, 
        SalesCount foreignSalesCount, 
        Money averageSaleAmount)
    {
        LocalSalesCount = localSalesCount;
        ForeignSalesCount = foreignSalesCount;
        AverageSaleAmount = averageSaleAmount;
        
        CalculateCommissions();
    }

    private void CalculateCommissions()
    {
        FCamaraCommissionAmount = CalculateFCamaraCommission();
        CompetitorCommissionAmount = CalculateCompetitorCommission();
    }

    private Money CalculateFCamaraCommission()
    {
        const decimal localCommissionRate = 0.20m; // 20%
        const decimal foreignCommissionRate = 0.35m; // 35%

        var localCommission = AverageSaleAmount * LocalSalesCount * localCommissionRate;
        var foreignCommission = AverageSaleAmount * ForeignSalesCount * foreignCommissionRate;

        return localCommission + foreignCommission;
    }

    private Money CalculateCompetitorCommission()
    {
        const decimal localCommissionRate = 0.02m; // 2%
        const decimal foreignCommissionRate = 0.0755m; // 7.55%

        var localCommission = AverageSaleAmount * LocalSalesCount * localCommissionRate;
        var foreignCommission = AverageSaleAmount * ForeignSalesCount * foreignCommissionRate;

        return localCommission + foreignCommission;
    }
}