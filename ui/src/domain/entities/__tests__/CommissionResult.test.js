import { CommissionResult } from '../CommissionResult.js';

describe('CommissionResult Entity', () => {
  describe('constructor', () => {
    it('should create CommissionResult from API response', () => {
      const apiResponse = {
        fCamaraCommissionAmount: 550,
        competitorCommissionAmount: 95.5,
        commissionDifference: 454.5,
        competitiveAdvantage: 475.65
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.fcamaraCommission.amount).toBe(550);
      expect(result.competitorCommission.amount).toBe(95.5);
      expect(result.commissionDifference.amount).toBe(454.5);
      expect(result.competitiveAdvantage).toBe(475.65);
    });

    it('should handle missing values with defaults', () => {
      const apiResponse = {};
      const result = new CommissionResult(apiResponse);
      
      expect(result.fcamaraCommission.amount).toBe(0);
      expect(result.competitorCommission.amount).toBe(0);
      expect(result.commissionDifference.amount).toBe(0);
      expect(result.competitiveAdvantage).toBe(0);
    });

    it('should handle null values with defaults', () => {
      const apiResponse = {
        fCamaraCommissionAmount: null,
        competitorCommissionAmount: null,
        commissionDifference: null,
        competitiveAdvantage: null
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.fcamaraCommission.amount).toBe(0);
      expect(result.competitorCommission.amount).toBe(0);
      expect(result.commissionDifference.amount).toBe(0);
      expect(result.competitiveAdvantage).toBe(0);
    });

    it('should handle partial API response', () => {
      const apiResponse = {
        fCamaraCommissionAmount: 100,
        competitorCommissionAmount: 50
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.fcamaraCommission.amount).toBe(100);
      expect(result.competitorCommission.amount).toBe(50);
      expect(result.commissionDifference.amount).toBe(0);
      expect(result.competitiveAdvantage).toBe(0);
    });
  });

  describe('hasBetterCommission', () => {
    it('should return true when FCamara has better commission', () => {
      const apiResponse = {
        fCamaraCommissionAmount: 550,
        competitorCommissionAmount: 95.5,
        commissionDifference: 454.5,
        competitiveAdvantage: 475.65
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.hasBetterCommission).toBe(true);
    });

    it('should return false when competitor has better commission', () => {
      const apiResponse = {
        fCamaraCommissionAmount: 50,
        competitorCommissionAmount: 100,
        commissionDifference: -50,
        competitiveAdvantage: -50
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.hasBetterCommission).toBe(false);
    });

    it('should return false when commissions are equal', () => {
      const apiResponse = {
        fCamaraCommissionAmount: 100,
        competitorCommissionAmount: 100,
        commissionDifference: 0,
        competitiveAdvantage: 0
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.hasBetterCommission).toBe(false);
    });
  });

  describe('competitiveAdvantageFormatted', () => {
    it('should format competitive advantage with one decimal place', () => {
      const apiResponse = {
        competitiveAdvantage: 475.6543
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.competitiveAdvantageFormatted).toBe('475.7%');
    });

    it('should handle zero competitive advantage', () => {
      const apiResponse = {
        competitiveAdvantage: 0
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.competitiveAdvantageFormatted).toBe('0.0%');
    });

    it('should handle negative competitive advantage', () => {
      const apiResponse = {
        competitiveAdvantage: -25.3
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.competitiveAdvantageFormatted).toBe('-25.3%');
    });

    it('should handle very small percentages', () => {
      const apiResponse = {
        competitiveAdvantage: 0.1234
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.competitiveAdvantageFormatted).toBe('0.1%');
    });
  });

  describe('Money object access', () => {
    it('should provide Money objects for monetary values', () => {
      const apiResponse = {
        fCamaraCommissionAmount: 550,
        competitorCommissionAmount: 95.5,
        commissionDifference: 454.5
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.fcamaraCommission.format()).toBe('£550.00');
      expect(result.competitorCommission.format()).toBe('£95.50');
      expect(result.commissionDifference.format()).toBe('£454.50');
    });

    it('should allow Money operations', () => {
      const apiResponse = {
        fCamaraCommissionAmount: 100,
        competitorCommissionAmount: 50
      };
      
      const result = new CommissionResult(apiResponse);
      const total = result.fcamaraCommission.add(result.competitorCommission);
      
      expect(total.amount).toBe(150);
    });
  });

  describe('edge cases', () => {
    it('should handle very large numbers', () => {
      const apiResponse = {
        fCamaraCommissionAmount: 1000000.99,
        competitorCommissionAmount: 500000.50,
        commissionDifference: 500000.49,
        competitiveAdvantage: 100.0
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.fcamaraCommission.amount).toBe(1000000.99);
      expect(result.competitorCommission.amount).toBe(500000.50);
    });

    it('should handle very small numbers', () => {
      const apiResponse = {
        fCamaraCommissionAmount: 0.01,
        competitorCommissionAmount: 0.005,
        commissionDifference: 0.005,
        competitiveAdvantage: 100.0
      };
      
      const result = new CommissionResult(apiResponse);
      
      expect(result.fcamaraCommission.amount).toBe(0.01);
      expect(result.competitorCommission.amount).toBe(0.005);
    });
  });
});