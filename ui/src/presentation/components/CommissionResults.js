export function CommissionResults({ result, isLoading }) {
  const hasResults = result && result.fcamaraCommission.amount > 0;

  return (
    <div className="bg-white rounded-lg shadow-lg p-6">
      <h2 className="text-2xl font-semibold text-gray-800 mb-6">Results</h2>
      
      <div className="space-y-4">
        <div className="bg-green-50 p-4 rounded-lg border border-green-200">
          <h3 className="text-lg font-semibold text-green-800 mb-2">FCamara Commission</h3>
          <p className="text-2xl font-bold text-green-600">
            {hasResults ? result.fcamaraCommission.format() : '£0.00'}
          </p>
          <p className="text-sm text-green-700 mt-1">20% local • 35% foreign</p>
        </div>
        
        <div className="bg-gray-50 p-4 rounded-lg border border-gray-200">
          <h3 className="text-lg font-semibold text-gray-800 mb-2">Competitor Commission</h3>
          <p className="text-2xl font-bold text-gray-600">
            {hasResults ? result.competitorCommission.format() : '£0.00'}
          </p>
          <p className="text-sm text-gray-700 mt-1">2% local • 7.55% foreign</p>
        </div>
        
        <div className="bg-blue-50 p-4 rounded-lg border border-blue-200">
          <h3 className="text-lg font-semibold text-blue-800 mb-2">Commission Difference</h3>
          <p className="text-2xl font-bold text-blue-600">
            {hasResults ? result.commissionDifference.format() : '£0.00'}
          </p>
          <p className="text-sm text-blue-700 mt-1">
            {hasResults ? `${result.competitiveAdvantageFormatted} higher than competitor` : '0% higher than competitor'}
          </p>
        </div>
      </div>
      
      {!hasResults && !isLoading && (
        <div className="text-center py-8 text-gray-500">
          <p>Enter sales data to see commission calculations</p>
        </div>
      )}
    </div>
  );
}