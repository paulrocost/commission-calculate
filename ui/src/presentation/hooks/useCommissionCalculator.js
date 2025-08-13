import { useState, useCallback } from 'react';
import { CommissionRequest } from '../../domain/entities/CommissionRequest.js';
import { CommissionCalculatorService } from '../../application/services/CommissionCalculatorService.js';

export function useCommissionCalculator() {
  const [result, setResult] = useState(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState('');

  const service = new CommissionCalculatorService();

  const calculateCommission = useCallback(async (requestData) => {
    setIsLoading(true);
    setError('');
    
    try {
      const commissionRequest = new CommissionRequest(
        requestData.localSalesCount,
        requestData.foreignSalesCount,
        requestData.averageSaleAmount
      );
      
      const calculationResult = await service.calculateCommission(commissionRequest);
      setResult(calculationResult);
    } catch (err) {
      setError(err.message);
      setResult(null);
    } finally {
      setIsLoading(false);
    }
  }, []);

  const clearResults = useCallback(() => {
    setResult(null);
    setError('');
  }, []);

  return {
    result,
    isLoading,
    error,
    calculateCommission,
    clearResults
  };
}