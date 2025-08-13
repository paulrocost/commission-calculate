import { CommissionResult } from '../../domain/entities/CommissionResult.js';

export class CommissionCalculatorService {
  constructor(apiUrl = '/api/commission/calculate') {
    this._apiUrl = apiUrl;
  }

  async calculateCommission(commissionRequest) {
    try {
      const validationErrors = commissionRequest.validate();
      if (validationErrors.length > 0) {
        throw new Error(`Validation failed: ${validationErrors.join(', ')}`);
      }

      const response = await fetch(this._apiUrl, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(commissionRequest.toApiRequest())
      });
      
      if (!response.ok) {
        const errorData = await response.json().catch(() => null);
        throw new Error(errorData?.error || `HTTP ${response.status}: Failed to calculate commission`);
      }
      
      const data = await response.json();
      return new CommissionResult(data);
    } catch (error) {
      if (error.name === 'TypeError' && error.message.includes('fetch')) {
        throw new Error('Network error: Unable to connect to the server');
      }
      throw error;
    }
  }
}