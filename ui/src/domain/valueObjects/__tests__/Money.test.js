import { Money } from '../Money.js';

describe('Money Value Object', () => {
  describe('constructor', () => {
    it('should create a Money instance with valid amount', () => {
      const money = new Money(100.50);
      expect(money.amount).toBe(100.50);
    });

    it('should accept zero as valid amount', () => {
      const money = new Money(0);
      expect(money.amount).toBe(0);
    });

    it('should throw error for negative amounts', () => {
      expect(() => new Money(-10)).toThrow('Amount cannot be negative');
    });

    it('should convert string numbers to numbers', () => {
      const money = new Money('100.50');
      expect(money.amount).toBe(100.50);
    });
  });

  describe('format', () => {
    it('should format with default currency (£)', () => {
      const money = new Money(100.50);
      expect(money.format()).toBe('£100.50');
    });

    it('should format with custom currency', () => {
      const money = new Money(100.50);
      expect(money.format('$')).toBe('$100.50');
    });

    it('should format with two decimal places', () => {
      const money = new Money(100);
      expect(money.format()).toBe('£100.00');
    });

    it('should handle very small amounts', () => {
      const money = new Money(0.01);
      expect(money.format()).toBe('£0.01');
    });
  });

  describe('arithmetic operations', () => {
    it('should add two Money instances', () => {
      const money1 = new Money(100);
      const money2 = new Money(50);
      const result = money1.add(money2);
      
      expect(result.amount).toBe(150);
      expect(result).toBeInstanceOf(Money);
    });

    it('should subtract two Money instances', () => {
      const money1 = new Money(100);
      const money2 = new Money(30);
      const result = money1.subtract(money2);
      
      expect(result.amount).toBe(70);
      expect(result).toBeInstanceOf(Money);
    });

    it('should multiply Money by a factor', () => {
      const money = new Money(100);
      const result = money.multiply(1.5);
      
      expect(result.amount).toBe(150);
      expect(result).toBeInstanceOf(Money);
    });

    it('should handle decimal arithmetic correctly', () => {
      const money1 = new Money(10.50);
      const money2 = new Money(5.25);
      const result = money1.add(money2);
      
      expect(result.amount).toBe(15.75);
    });
  });

  describe('equals', () => {
    it('should return true for equal amounts', () => {
      const money1 = new Money(100);
      const money2 = new Money(100);
      
      expect(money1.equals(money2)).toBe(true);
    });

    it('should return false for different amounts', () => {
      const money1 = new Money(100);
      const money2 = new Money(150);
      
      expect(money1.equals(money2)).toBe(false);
    });

    it('should handle decimal comparison correctly', () => {
      const money1 = new Money(10.50);
      const money2 = new Money(10.50);
      
      expect(money1.equals(money2)).toBe(true);
    });
  });
});