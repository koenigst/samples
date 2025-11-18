import { describe, expect, it } from 'vitest';
import { render, screen, within } from "@testing-library/react";
import App from './App';

describe('App component', () => {
  it('Has navigation elements', () => {
    render(<App />);
    expect(within(screen.getByRole('navigation')).getAllByRole('link').map(e => e.innerHTML)).toMatchSnapshot();
  })
});
