import { useState } from 'react';

export function CommissionForm({ onSubmit, isLoading, error }) {
  const [formData, setFormData] = useState({
    localSalesCount: '',
    foreignSalesCount: '',
    averageSaleAmount: ''
  });

  const handleInputChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    
    const requestData = {
      localSalesCount: parseInt(formData.localSalesCount) || 0,
      foreignSalesCount: parseInt(formData.foreignSalesCount) || 0,
      averageSaleAmount: parseFloat(formData.averageSaleAmount) || 0
    };
    
    onSubmit(requestData);
  };

  return (
    <div className="bg-white rounded-lg shadow-lg p-6">
      <h2 className="text-2xl font-semibold text-gray-800 mb-6">Calculate Commission</h2>
      
      <form onSubmit={handleSubmit} className="space-y-4">
        <div>
          <label htmlFor="localSalesCount" className="block text-sm font-medium text-gray-700 mb-2">
            Local Sales Count
          </label>
          <input
            type="number"
            id="localSalesCount"
            name="localSalesCount"
            value={formData.localSalesCount}
            onChange={handleInputChange}
            className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            placeholder="Enter number of local sales"
            min="0"
            required
          />
        </div>

        <div>
          <label htmlFor="foreignSalesCount" className="block text-sm font-medium text-gray-700 mb-2">
            Foreign Sales Count
          </label>
          <input
            type="number"
            id="foreignSalesCount"
            name="foreignSalesCount"
            value={formData.foreignSalesCount}
            onChange={handleInputChange}
            className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            placeholder="Enter number of foreign sales"
            min="0"
            required
          />
        </div>

        <div>
          <label htmlFor="averageSaleAmount" className="block text-sm font-medium text-gray-700 mb-2">
            Average Sale Amount (£)
          </label>
          <input
            type="number"
            id="averageSaleAmount"
            name="averageSaleAmount"
            value={formData.averageSaleAmount}
            onChange={handleInputChange}
            className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            placeholder="Enter average sale amount"
            min="0.01"
            step="0.01"
            required
          />
        </div>

        <button
          type="submit"
          disabled={isLoading}
          className="w-full bg-blue-600 text-white py-2 px-4 rounded-md hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
        >
          {isLoading ? 'Calculating...' : 'Calculate Commission'}
        </button>
      </form>
      
      {error && (
        <div className="mt-4 p-3 bg-red-100 border border-red-400 text-red-700 rounded-md">
          {error}
        </div>
      )}
    </div>
  );
}