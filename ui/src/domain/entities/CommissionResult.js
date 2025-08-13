import { Money } from '../valueObjects/Money.js';

export class CommissionResult {
  constructor(apiResponse) {
    this._fcamaraCommission = new Money(apiResponse.fCamaraCommissionAmount || 0);
    this._competitorCommission = new Money(apiResponse.competitorCommissionAmount || 0);
    this._commissionDifference = new Money(apiResponse.commissionDifference || 0);
    this._competitiveAdvantage = Number(apiResponse.competitiveAdvantage || 0);
  }

  get fcamaraCommission() {
    return this._fcamaraCommission;
  }

  get competitorCommission() {
    return this._competitorCommission;
  }

  get commissionDifference() {
    return this._commissionDifference;
  }

  get competitiveAdvantage() {
    return this._competitiveAdvantage;
  }

  get hasBetterCommission() {
    return this._commissionDifference.amount > 0;
  }

  get competitiveAdvantageFormatted() {
    return `${this._competitiveAdvantage.toFixed(1)}%`;
  }
}