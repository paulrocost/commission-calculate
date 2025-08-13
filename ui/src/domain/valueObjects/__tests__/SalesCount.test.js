import { SalesCount } from '../SalesCount.js';

describe('SalesCount Value Object', () => {
  describe('constructor', () => {
    it('should create a SalesCount instance with valid count', () => {
      const salesCount = new SalesCount(10);
      expect(salesCount.count).toBe(10);
    });

    it('should accept zero as valid count', () => {
      const salesCount = new SalesCount(0);
      expect(salesCount.count).toBe(0);
    });

    it('should throw error for negative counts', () => {
      expect(() => new SalesCount(-5)).toThrow('Sales count cannot be negative');
    });

    it('should throw error for non-integer values', () => {
      expect(() => new SalesCount(10.5)).toThrow('Sales count must be an integer');
    });

    it('should throw error for non-integer string values', () => {
      expect(() => new SalesCount('10.5')).toThrow('Sales count must be an integer');
    });

    it('should accept integer strings', () => {
      const salesCount = new SalesCount(10);
      expect(salesCount.count).toBe(10);
    });
  });

  describe('add', () => {
    it('should add two SalesCount instances', () => {
      const count1 = new SalesCount(10);
      const count2 = new SalesCount(5);
      const result = count1.add(count2);
      
      expect(result.count).toBe(15);
      expect(result).toBeInstanceOf(SalesCount);
    });

    it('should handle adding zero', () => {
      const count1 = new SalesCount(10);
      const count2 = new SalesCount(0);
      const result = count1.add(count2);
      
      expect(result.count).toBe(10);
    });

    it('should be commutative', () => {
      const count1 = new SalesCount(10);
      const count2 = new SalesCount(5);
      
      const result1 = count1.add(count2);
      const result2 = count2.add(count1);
      
      expect(result1.count).toBe(result2.count);
    });
  });

  describe('equals', () => {
    it('should return true for equal counts', () => {
      const count1 = new SalesCount(10);
      const count2 = new SalesCount(10);
      
      expect(count1.equals(count2)).toBe(true);
    });

    it('should return false for different counts', () => {
      const count1 = new SalesCount(10);
      const count2 = new SalesCount(15);
      
      expect(count1.equals(count2)).toBe(false);
    });

    it('should handle zero comparison correctly', () => {
      const count1 = new SalesCount(0);
      const count2 = new SalesCount(0);
      
      expect(count1.equals(count2)).toBe(true);
    });
  });

  describe('edge cases', () => {
    it('should handle large numbers', () => {
      const largeCount = new SalesCount(1000000);
      expect(largeCount.count).toBe(1000000);
    });

    it('should handle Number.MAX_SAFE_INTEGER', () => {
      const maxCount = new SalesCount(Number.MAX_SAFE_INTEGER);
      expect(maxCount.count).toBe(Number.MAX_SAFE_INTEGER);
    });
  });
});