import { CommissionRequest } from '../CommissionRequest.js';

describe('CommissionRequest Entity', () => {
  describe('constructor', () => {
    it('should create a valid CommissionRequest', () => {
      const request = new CommissionRequest(10, 5, 100);
      
      expect(request.localSalesCount.count).toBe(10);
      expect(request.foreignSalesCount.count).toBe(5);
      expect(request.averageSaleAmount.amount).toBe(100);
    });

    it('should handle zero values', () => {
      const request = new CommissionRequest(0, 0, 50);
      
      expect(request.localSalesCount.count).toBe(0);
      expect(request.foreignSalesCount.count).toBe(0);
      expect(request.averageSaleAmount.amount).toBe(50);
    });

    it('should throw error for negative local sales count', () => {
      expect(() => new CommissionRequest(-1, 5, 100))
        .toThrow('Sales count cannot be negative');
    });

    it('should throw error for negative foreign sales count', () => {
      expect(() => new CommissionRequest(10, -1, 100))
        .toThrow('Sales count cannot be negative');
    });

    it('should throw error for negative average sale amount', () => {
      expect(() => new CommissionRequest(10, 5, -100))
        .toThrow('Amount cannot be negative');
    });

    it('should throw error for non-integer sales counts', () => {
      expect(() => new CommissionRequest(10.5, 5, 100))
        .toThrow('Sales count must be an integer');
    });
  });

  describe('toApiRequest', () => {
    it('should convert to API request format', () => {
      const request = new CommissionRequest(10, 5, 100.50);
      const apiRequest = request.toApiRequest();
      
      expect(apiRequest).toEqual({
        localSalesCount: 10,
        foreignSalesCount: 5,
        averageSaleAmount: 100.50
      });
    });

    it('should handle zero values in API format', () => {
      const request = new CommissionRequest(0, 0, 1);
      const apiRequest = request.toApiRequest();
      
      expect(apiRequest).toEqual({
        localSalesCount: 0,
        foreignSalesCount: 0,
        averageSaleAmount: 1
      });
    });
  });

  describe('validate', () => {
    it('should return empty array for valid request', () => {
      const request = new CommissionRequest(10, 5, 100);
      const errors = request.validate();
      
      expect(errors).toEqual([]);
    });

    it('should return error when both sales counts are zero', () => {
      const request = new CommissionRequest(0, 0, 100);
      const errors = request.validate();
      
      expect(errors).toContain('At least one sales count must be greater than zero');
    });

    it('should return error when average sale amount is zero', () => {
      const request = new CommissionRequest(10, 5, 0);
      const errors = request.validate();
      
      expect(errors).toContain('Average sale amount must be greater than zero');
    });

    it('should return multiple errors when multiple validations fail', () => {
      const request = new CommissionRequest(0, 0, 0);
      const errors = request.validate();
      
      expect(errors).toHaveLength(2);
      expect(errors).toContain('At least one sales count must be greater than zero');
      expect(errors).toContain('Average sale amount must be greater than zero');
    });

    it('should pass validation with only local sales', () => {
      const request = new CommissionRequest(10, 0, 100);
      const errors = request.validate();
      
      expect(errors).toEqual([]);
    });

    it('should pass validation with only foreign sales', () => {
      const request = new CommissionRequest(0, 5, 100);
      const errors = request.validate();
      
      expect(errors).toEqual([]);
    });

    it('should pass validation with minimal valid amounts', () => {
      const request = new CommissionRequest(1, 0, 0.01);
      const errors = request.validate();
      
      expect(errors).toEqual([]);
    });
  });

  describe('edge cases', () => {
    it('should handle large numbers', () => {
      const request = new CommissionRequest(1000000, 500000, 10000.99);
      
      expect(request.localSalesCount.count).toBe(1000000);
      expect(request.foreignSalesCount.count).toBe(500000);
      expect(request.averageSaleAmount.amount).toBe(10000.99);
    });

    it('should handle very small decimal amounts', () => {
      const request = new CommissionRequest(1, 1, 0.01);
      
      expect(request.averageSaleAmount.amount).toBe(0.01);
    });
  });
});