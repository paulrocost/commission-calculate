import { SalesCount } from '../valueObjects/SalesCount.js';
import { Money } from '../valueObjects/Money.js';

export class CommissionRequest {
  constructor(localSalesCount, foreignSalesCount, averageSaleAmount) {
    this._localSalesCount = new SalesCount(localSalesCount);
    this._foreignSalesCount = new SalesCount(foreignSalesCount);
    this._averageSaleAmount = new Money(averageSaleAmount);
  }

  get localSalesCount() {
    return this._localSalesCount;
  }

  get foreignSalesCount() {
    return this._foreignSalesCount;
  }

  get averageSaleAmount() {
    return this._averageSaleAmount;
  }

  toApiRequest() {
    return {
      localSalesCount: this._localSalesCount.count,
      foreignSalesCount: this._foreignSalesCount.count,
      averageSaleAmount: this._averageSaleAmount.amount
    };
  }

  validate() {
    const errors = [];
    
    if (this._localSalesCount.count === 0 && this._foreignSalesCount.count === 0) {
      errors.push('At least one sales count must be greater than zero');
    }
    
    if (this._averageSaleAmount.amount <= 0) {
      errors.push('Average sale amount must be greater than zero');
    }
    
    return errors;
  }
}