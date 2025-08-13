import { render, screen } from '@testing-library/react';
import { CommissionRatesInfo } from '../CommissionRatesInfo.js';

describe('CommissionRatesInfo Component', () => {
  it('should render commission rates title', () => {
    render(<CommissionRatesInfo />);
    
    const title = screen.getByText('Commission Rates');
    expect(title).toBeInTheDocument();
    expect(title.tagName).toBe('H3');
  });

  it('should display FCamara rates section', () => {
    render(<CommissionRatesInfo />);
    
    const fcamaraTitle = screen.getByText('FCamara Rates');
    expect(fcamaraTitle).toBeInTheDocument();
    expect(fcamaraTitle.tagName).toBe('H4');
    
    expect(screen.getByText('• Local Sales: 20% commission')).toBeInTheDocument();
    expect(screen.getByText('• Foreign Sales: 35% commission')).toBeInTheDocument();
  });

  it('should display competitor rates section', () => {
    render(<CommissionRatesInfo />);
    
    const competitorTitle = screen.getByText('Competitor Rates');
    expect(competitorTitle).toBeInTheDocument();
    expect(competitorTitle.tagName).toBe('H4');
    
    expect(screen.getByText('• Local Sales: 2% commission')).toBeInTheDocument();
    expect(screen.getByText('• Foreign Sales: 7.55% commission')).toBeInTheDocument();
  });

  it('should have proper styling classes', () => {
    render(<CommissionRatesInfo />);
    
    const container = screen.getByText('Commission Rates').closest('div');
    expect(container).toHaveClass('mt-8', 'bg-white', 'rounded-lg', 'shadow-lg', 'p-6');
    
    const grid = container.querySelector('.grid');
    expect(grid).toHaveClass('grid', 'md:grid-cols-2', 'gap-6');
  });

  it('should apply correct styling to FCamara section', () => {
    render(<CommissionRatesInfo />);
    
    const fcamaraTitle = screen.getByText('FCamara Rates');
    expect(fcamaraTitle).toHaveClass('font-semibold', 'text-green-700', 'mb-2');
    
    const fcamaraList = fcamaraTitle.nextElementSibling;
    expect(fcamaraList).toHaveClass('text-sm', 'text-gray-700', 'space-y-1');
  });

  it('should apply correct styling to competitor section', () => {
    render(<CommissionRatesInfo />);
    
    const competitorTitle = screen.getByText('Competitor Rates');
    expect(competitorTitle).toHaveClass('font-semibold', 'text-gray-700', 'mb-2');
    
    const competitorList = competitorTitle.nextElementSibling;
    expect(competitorList).toHaveClass('text-sm', 'text-gray-700', 'space-y-1');
  });

  it('should be accessible', () => {
    render(<CommissionRatesInfo />);
    
    // Check for proper heading hierarchy
    const mainHeading = screen.getByRole('heading', { level: 3, name: 'Commission Rates' });
    expect(mainHeading).toBeInTheDocument();
    
    const subHeadings = screen.getAllByRole('heading', { level: 4 });
    expect(subHeadings).toHaveLength(2);
    expect(subHeadings[0]).toHaveTextContent('FCamara Rates');
    expect(subHeadings[1]).toHaveTextContent('Competitor Rates');
  });

  it('should contain all rate information', () => {
    render(<CommissionRatesInfo />);
    
    // Verify all commission rates are displayed
    const rateTexts = [
      '• Local Sales: 20% commission',
      '• Foreign Sales: 35% commission',
      '• Local Sales: 2% commission',
      '• Foreign Sales: 7.55% commission'
    ];
    
    rateTexts.forEach(text => {
      expect(screen.getByText(text)).toBeInTheDocument();
    });
  });

  it('should use proper list structure', () => {
    render(<CommissionRatesInfo />);
    
    const lists = screen.getAllByRole('list');
    expect(lists).toHaveLength(2);
    
    const listItems = screen.getAllByRole('listitem');
    expect(listItems).toHaveLength(4);
  });

  it('should have consistent text styling', () => {
    render(<CommissionRatesInfo />);
    
    const listItems = screen.getAllByRole('listitem');
    listItems.forEach(item => {
      expect(item).toHaveTextContent(/• .*: .*% commission/);
    });
  });

  it('should render as a standalone component', () => {
    const { container } = render(<CommissionRatesInfo />);
    
    // Should render without requiring any props
    expect(container.firstChild).toBeInTheDocument();
    expect(screen.getByText('Commission Rates')).toBeInTheDocument();
  });

  it('should maintain responsive design classes', () => {
    render(<CommissionRatesInfo />);
    
    const gridContainer = screen.getByText('FCamara Rates').closest('.grid');
    expect(gridContainer).toHaveClass('md:grid-cols-2');
  });

  it('should have proper color coding', () => {
    render(<CommissionRatesInfo />);
    
    const fcamaraTitle = screen.getByText('FCamara Rates');
    const competitorTitle = screen.getByText('Competitor Rates');
    
    // FCamara should have green color (representing higher/better rates)
    expect(fcamaraTitle).toHaveClass('text-green-700');
    
    // Competitor should have neutral gray color
    expect(competitorTitle).toHaveClass('text-gray-700');
  });
});