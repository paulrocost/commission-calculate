export class Money {
  constructor(amount) {
    if (amount < 0) {
      throw new Error('Amount cannot be negative');
    }
    this._amount = Number(amount);
  }

  get amount() {
    return this._amount;
  }

  format(currency = '£') {
    return `${currency}${this._amount.toFixed(2)}`;
  }

  add(other) {
    return new Money(this._amount + other.amount);
  }

  subtract(other) {
    return new Money(this._amount - other.amount);
  }

  multiply(factor) {
    return new Money(this._amount * factor);
  }

  equals(other) {
    return this._amount === other.amount;
  }
}