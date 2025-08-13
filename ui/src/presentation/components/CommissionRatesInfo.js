export function CommissionRatesInfo() {
  return (
    <div className="mt-8 bg-white rounded-lg shadow-lg p-6">
      <h3 className="text-xl font-semibold text-gray-800 mb-4">Commission Rates</h3>
      <div className="grid md:grid-cols-2 gap-6">
        <div>
          <h4 className="font-semibold text-green-700 mb-2">FCamara Rates</h4>
          <ul className="text-sm text-gray-700 space-y-1">
            <li>• Local Sales: 20% commission</li>
            <li>• Foreign Sales: 35% commission</li>
          </ul>
        </div>
        <div>
          <h4 className="font-semibold text-gray-700 mb-2">Competitor Rates</h4>
          <ul className="text-sm text-gray-700 space-y-1">
            <li>• Local Sales: 2% commission</li>
            <li>• Foreign Sales: 7.55% commission</li>
          </ul>
        </div>
      </div>
    </div>
  );
}