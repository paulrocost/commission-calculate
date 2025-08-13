export class SalesCount {
  constructor(count) {
    if (count < 0) {
      throw new Error('Sales count cannot be negative');
    }
    if (!Number.isInteger(count)) {
      throw new Error('Sales count must be an integer');
    }
    this._count = count;
  }

  get count() {
    return this._count;
  }

  add(other) {
    return new SalesCount(this._count + other.count);
  }

  equals(other) {
    return this._count === other.count;
  }
}