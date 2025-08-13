import { renderHook, act } from '@testing-library/react';
import { useCommissionCalculator } from '../useCommissionCalculator.js';

// Mock the CommissionCalculatorService
jest.mock('../../../application/services/CommissionCalculatorService.js', () => {
  return {
    CommissionCalculatorService: jest.fn().mockImplementation(() => {
      return {
        calculateCommission: jest.fn()
      };
    })
  };
});

// Mock the CommissionRequest and CommissionResult
jest.mock('../../../domain/entities/CommissionRequest.js', () => {
  return {
    CommissionRequest: jest.fn().mockImplementation((local, foreign, average) => {
      return {
        localSalesCount: { count: local },
        foreignSalesCount: { count: foreign },
        averageSaleAmount: { amount: average }
      };
    })
  };
});

import { CommissionCalculatorService } from '../../../application/services/CommissionCalculatorService.js';
import { CommissionRequest } from '../../../domain/entities/CommissionRequest.js';

describe('useCommissionCalculator Hook', () => {
  let mockService;
  let mockCalculateCommission;

  beforeEach(() => {
    mockCalculateCommission = jest.fn();
    mockService = {
      calculateCommission: mockCalculateCommission
    };
    CommissionCalculatorService.mockImplementation(() => mockService);
    CommissionRequest.mockClear();
  });

  afterEach(() => {
    jest.clearAllMocks();
  });

  it('should initialize with default state', () => {
    const { result } = renderHook(() => useCommissionCalculator());

    expect(result.current.result).toBeNull();
    expect(result.current.isLoading).toBe(false);
    expect(result.current.error).toBe('');
    expect(typeof result.current.calculateCommission).toBe('function');
    expect(typeof result.current.clearResults).toBe('function');
  });

  it('should handle successful commission calculation', async () => {
    const mockResult = {
      fcamaraCommission: { amount: 550 },
      competitorCommission: { amount: 95.5 }
    };
    
    mockCalculateCommission.mockResolvedValueOnce(mockResult);

    const { result } = renderHook(() => useCommissionCalculator());

    await act(async () => {
      await result.current.calculateCommission({
        localSalesCount: 10,
        foreignSalesCount: 5,
        averageSaleAmount: 100
      });
    });

    expect(result.current.result).toBe(mockResult);
    expect(result.current.isLoading).toBe(false);
    expect(result.current.error).toBe('');
    
    expect(CommissionRequest).toHaveBeenCalledWith(10, 5, 100);
    expect(mockCalculateCommission).toHaveBeenCalledWith(
      expect.objectContaining({
        localSalesCount: { count: 10 },
        foreignSalesCount: { count: 5 },
        averageSaleAmount: { amount: 100 }
      })
    );
  });

  it('should handle loading state during calculation', async () => {
    let resolvePromise;
    const promise = new Promise((resolve) => {
      resolvePromise = resolve;
    });
    
    mockCalculateCommission.mockReturnValueOnce(promise);

    const { result } = renderHook(() => useCommissionCalculator());

    act(() => {
      result.current.calculateCommission({
        localSalesCount: 10,
        foreignSalesCount: 5,
        averageSaleAmount: 100
      });
    });

    expect(result.current.isLoading).toBe(true);
    expect(result.current.error).toBe('');
    expect(result.current.result).toBeNull();

    await act(async () => {
      resolvePromise({ fcamaraCommission: { amount: 100 } });
      await promise;
    });

    expect(result.current.isLoading).toBe(false);
  });

  it('should handle calculation errors', async () => {
    const errorMessage = 'Network error occurred';
    mockCalculateCommission.mockRejectedValueOnce(new Error(errorMessage));

    const { result } = renderHook(() => useCommissionCalculator());

    await act(async () => {
      await result.current.calculateCommission({
        localSalesCount: 10,
        foreignSalesCount: 5,
        averageSaleAmount: 100
      });
    });

    expect(result.current.result).toBeNull();
    expect(result.current.isLoading).toBe(false);
    expect(result.current.error).toBe(errorMessage);
  });

  it('should clear results and errors', () => {
    const { result } = renderHook(() => useCommissionCalculator());

    // Manually set some state to test clearing
    act(() => {
      result.current.result = { fcamaraCommission: { amount: 100 } };
      result.current.error = 'Some error';
    });

    act(() => {
      result.current.clearResults();
    });

    expect(result.current.result).toBeNull();
    expect(result.current.error).toBe('');
  });

  it('should clear error when starting new calculation', async () => {
    const { result } = renderHook(() => useCommissionCalculator());

    // First, cause an error
    mockCalculateCommission.mockRejectedValueOnce(new Error('First error'));
    
    await act(async () => {
      await result.current.calculateCommission({
        localSalesCount: 0,
        foreignSalesCount: 0,
        averageSaleAmount: 0
      });
    });

    expect(result.current.error).toBe('First error');

    // Now make a successful call
    mockCalculateCommission.mockResolvedValueOnce({ fcamaraCommission: { amount: 100 } });
    
    await act(async () => {
      await result.current.calculateCommission({
        localSalesCount: 10,
        foreignSalesCount: 5,
        averageSaleAmount: 100
      });
    });

    expect(result.current.error).toBe('');
  });

  it('should handle zero values in request data', async () => {
    const mockResult = {
      fcamaraCommission: { amount: 0 },
      competitorCommission: { amount: 0 }
    };
    
    mockCalculateCommission.mockResolvedValueOnce(mockResult);

    const { result } = renderHook(() => useCommissionCalculator());

    await act(async () => {
      await result.current.calculateCommission({
        localSalesCount: 0,
        foreignSalesCount: 0,
        averageSaleAmount: 0
      });
    });

    expect(CommissionRequest).toHaveBeenCalledWith(0, 0, 0);
    expect(result.current.result).toBe(mockResult);
  });

  it('should handle decimal values in request data', async () => {
    const mockResult = {
      fcamaraCommission: { amount: 157.5 },
      competitorCommission: { amount: 31.5 }
    };
    
    mockCalculateCommission.mockResolvedValueOnce(mockResult);

    const { result } = renderHook(() => useCommissionCalculator());

    await act(async () => {
      await result.current.calculateCommission({
        localSalesCount: 10,
        foreignSalesCount: 5,
        averageSaleAmount: 150.75
      });
    });

    expect(CommissionRequest).toHaveBeenCalledWith(10, 5, 150.75);
    expect(result.current.result).toBe(mockResult);
  });

  it('should maintain function reference stability', () => {
    const { result, rerender } = renderHook(() => useCommissionCalculator());

    const initialCalculateCommission = result.current.calculateCommission;
    const initialClearResults = result.current.clearResults;

    rerender();

    expect(result.current.calculateCommission).toBe(initialCalculateCommission);
    expect(result.current.clearResults).toBe(initialClearResults);
  });

  it('should handle multiple consecutive calculations', async () => {
    const { result } = renderHook(() => useCommissionCalculator());

    // First calculation
    const firstResult = { fcamaraCommission: { amount: 100 } };
    mockCalculateCommission.mockResolvedValueOnce(firstResult);
    
    await act(async () => {
      await result.current.calculateCommission({
        localSalesCount: 5,
        foreignSalesCount: 3,
        averageSaleAmount: 50
      });
    });

    expect(result.current.result).toBe(firstResult);

    // Second calculation
    const secondResult = { fcamaraCommission: { amount: 200 } };
    mockCalculateCommission.mockResolvedValueOnce(secondResult);
    
    await act(async () => {
      await result.current.calculateCommission({
        localSalesCount: 10,
        foreignSalesCount: 6,
        averageSaleAmount: 100
      });
    });

    expect(result.current.result).toBe(secondResult);
    expect(mockCalculateCommission).toHaveBeenCalledTimes(2);
  });

  it('should reset result when error occurs', async () => {
    const { result } = renderHook(() => useCommissionCalculator());

    // First, successful calculation
    const successResult = { fcamaraCommission: { amount: 100 } };
    mockCalculateCommission.mockResolvedValueOnce(successResult);
    
    await act(async () => {
      await result.current.calculateCommission({
        localSalesCount: 10,
        foreignSalesCount: 5,
        averageSaleAmount: 100
      });
    });

    expect(result.current.result).toBe(successResult);

    // Then, failed calculation
    mockCalculateCommission.mockRejectedValueOnce(new Error('Calculation failed'));
    
    await act(async () => {
      await result.current.calculateCommission({
        localSalesCount: 0,
        foreignSalesCount: 0,
        averageSaleAmount: 0
      });
    });

    expect(result.current.result).toBeNull();
    expect(result.current.error).toBe('Calculation failed');
  });
});