import { CommissionCalculatorService } from '../CommissionCalculatorService.js';
import { CommissionRequest } from '../../../domain/entities/CommissionRequest.js';
import { CommissionResult } from '../../../domain/entities/CommissionResult.js';

// Mock fetch globally
global.fetch = jest.fn();

describe('CommissionCalculatorService', () => {
  let service;

  beforeEach(() => {
    service = new CommissionCalculatorService();
    fetch.mockClear();
  });

  describe('constructor', () => {
    it('should create service with default API URL', () => {
      const defaultService = new CommissionCalculatorService();
      expect(defaultService._apiUrl).toBe('/api/commission/calculate');
    });

    it('should create service with custom API URL', () => {
      const customService = new CommissionCalculatorService('/custom/api/endpoint');
      expect(customService._apiUrl).toBe('/custom/api/endpoint');
    });
  });

  describe('calculateCommission', () => {
    it('should successfully calculate commission', async () => {
      const mockResponse = {
        fCamaraCommissionAmount: 550,
        competitorCommissionAmount: 95.5,
        commissionDifference: 454.5,
        competitiveAdvantage: 475.65
      };

      fetch.mockResolvedValueOnce({
        ok: true,
        json: async () => mockResponse
      });

      const request = new CommissionRequest(10, 5, 100);
      const result = await service.calculateCommission(request);

      expect(result).toBeInstanceOf(CommissionResult);
      expect(result.fcamaraCommission.amount).toBe(550);
      expect(result.competitorCommission.amount).toBe(95.5);
      
      expect(fetch).toHaveBeenCalledWith('/api/commission/calculate', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          localSalesCount: 10,
          foreignSalesCount: 5,
          averageSaleAmount: 100
        })
      });
    });

    it('should validate request before sending to API', async () => {
      const invalidRequest = new CommissionRequest(0, 0, 0);
      
      await expect(service.calculateCommission(invalidRequest))
        .rejects.toThrow('Validation failed: At least one sales count must be greater than zero, Average sale amount must be greater than zero');
      
      expect(fetch).not.toHaveBeenCalled();
    });

    it('should handle HTTP error responses', async () => {
      fetch.mockResolvedValueOnce({
        ok: false,
        status: 400,
        json: async () => ({ error: 'Invalid request data' })
      });

      const request = new CommissionRequest(10, 5, 100);
      
      await expect(service.calculateCommission(request))
        .rejects.toThrow('Invalid request data');
    });

    it('should handle HTTP error without error message', async () => {
      fetch.mockResolvedValueOnce({
        ok: false,
        status: 500,
        json: async () => ({})
      });

      const request = new CommissionRequest(10, 5, 100);
      
      await expect(service.calculateCommission(request))
        .rejects.toThrow('HTTP 500: Failed to calculate commission');
    });

    it('should handle malformed JSON response', async () => {
      fetch.mockResolvedValueOnce({
        ok: false,
        status: 400,
        json: async () => { throw new Error('Invalid JSON'); }
      });

      const request = new CommissionRequest(10, 5, 100);
      
      await expect(service.calculateCommission(request))
        .rejects.toThrow('HTTP 400: Failed to calculate commission');
    });

    it('should handle network errors', async () => {
      fetch.mockRejectedValueOnce(new TypeError('Failed to fetch'));

      const request = new CommissionRequest(10, 5, 100);
      
      await expect(service.calculateCommission(request))
        .rejects.toThrow('Network error: Unable to connect to the server');
    });

    it('should handle generic fetch errors', async () => {
      fetch.mockRejectedValueOnce(new Error('Some other error'));

      const request = new CommissionRequest(10, 5, 100);
      
      await expect(service.calculateCommission(request))
        .rejects.toThrow('Some other error');
    });

    it('should send correct request format', async () => {
      const mockResponse = {
        fCamaraCommissionAmount: 100,
        competitorCommissionAmount: 50,
        commissionDifference: 50,
        competitiveAdvantage: 100
      };

      fetch.mockResolvedValueOnce({
        ok: true,
        json: async () => mockResponse
      });

      const request = new CommissionRequest(20, 10, 250.75);
      await service.calculateCommission(request);

      expect(fetch).toHaveBeenCalledWith('/api/commission/calculate', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          localSalesCount: 20,
          foreignSalesCount: 10,
          averageSaleAmount: 250.75
        })
      });
    });

    it('should handle successful response with minimal data', async () => {
      const mockResponse = {
        fCamaraCommissionAmount: 0,
        competitorCommissionAmount: 0
      };

      fetch.mockResolvedValueOnce({
        ok: true,
        json: async () => mockResponse
      });

      const request = new CommissionRequest(1, 0, 1);
      const result = await service.calculateCommission(request);

      expect(result).toBeInstanceOf(CommissionResult);
      expect(result.fcamaraCommission.amount).toBe(0);
      expect(result.competitorCommission.amount).toBe(0);
      expect(result.commissionDifference.amount).toBe(0);
      expect(result.competitiveAdvantage).toBe(0);
    });
  });

  describe('edge cases', () => {
    it('should handle very large numbers', async () => {
      const mockResponse = {
        fCamaraCommissionAmount: 1000000.99,
        competitorCommissionAmount: 500000.50,
        commissionDifference: 500000.49,
        competitiveAdvantage: 100.0
      };

      fetch.mockResolvedValueOnce({
        ok: true,
        json: async () => mockResponse
      });

      const request = new CommissionRequest(1000000, 500000, 1000);
      const result = await service.calculateCommission(request);

      expect(result.fcamaraCommission.amount).toBe(1000000.99);
      expect(result.competitorCommission.amount).toBe(500000.50);
    });

    it('should handle decimal precision correctly', async () => {
      const mockResponse = {
        fCamaraCommissionAmount: 123.456789,
        competitorCommissionAmount: 67.891234,
        commissionDifference: 55.565555,
        competitiveAdvantage: 82.35
      };

      fetch.mockResolvedValueOnce({
        ok: true,
        json: async () => mockResponse
      });

      const request = new CommissionRequest(10, 5, 100.50);
      const result = await service.calculateCommission(request);

      expect(result.fcamaraCommission.amount).toBe(123.456789);
      expect(result.competitorCommission.amount).toBe(67.891234);
    });
  });
});