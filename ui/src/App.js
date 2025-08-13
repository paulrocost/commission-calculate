import { PageHeader } from './presentation/components/PageHeader.js';
import { CommissionForm } from './presentation/components/CommissionForm.js';
import { CommissionResults } from './presentation/components/CommissionResults.js';
import { CommissionRatesInfo } from './presentation/components/CommissionRatesInfo.js';
import { useCommissionCalculator } from './presentation/hooks/useCommissionCalculator.js';

function App() {
  const { result, isLoading, error, calculateCommission } = useCommissionCalculator();

  return (
    <div className="min-h-screen bg-gradient-to-br from-blue-50 to-indigo-100">
      <div className="container mx-auto px-4 py-8">
        <div className="max-w-4xl mx-auto">
          <PageHeader />

          <div className="grid md:grid-cols-2 gap-8">
            <CommissionForm 
              onSubmit={calculateCommission}
              isLoading={isLoading}
              error={error}
            />
            <CommissionResults 
              result={result}
              isLoading={isLoading}
            />
          </div>
          
          <CommissionRatesInfo />
        </div>
      </div>
    </div>
  );
}

export default App;
