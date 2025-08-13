import { render, screen } from '@testing-library/react';
import { PageHeader } from '../PageHeader.js';

describe('PageHeader Component', () => {
  it('should render the main title', () => {
    render(<PageHeader />);
    
    const title = screen.getByText('FCamara Commission Calculator');
    expect(title).toBeInTheDocument();
    expect(title).toHaveClass('text-4xl', 'font-bold', 'text-gray-900');
  });

  it('should render the subtitle', () => {
    render(<PageHeader />);
    
    const subtitle = screen.getByText('Compare commission rates with competitors');
    expect(subtitle).toBeInTheDocument();
    expect(subtitle).toHaveClass('text-lg', 'text-gray-600');
  });

  it('should have proper container styling', () => {
    render(<PageHeader />);
    
    const container = screen.getByText('FCamara Commission Calculator').closest('div');
    expect(container).toHaveClass('text-center', 'mb-8');
  });

  it('should render as a heading hierarchy', () => {
    render(<PageHeader />);
    
    const title = screen.getByRole('heading', { level: 1 });
    expect(title).toHaveTextContent('FCamara Commission Calculator');
  });

  it('should be accessible', () => {
    render(<PageHeader />);
    
    // Check that the main heading is properly structured
    const title = screen.getByRole('heading', { level: 1 });
    expect(title).toBeInTheDocument();
    
    // Check that descriptive text is present
    const description = screen.getByText('Compare commission rates with competitors');
    expect(description).toBeInTheDocument();
  });
});