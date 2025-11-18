import { describe, expect, it } from 'vitest';
import { render, screen } from "@testing-library/react";
import App from './App';

describe('App component', () => {
  it('Has a list', () => {
    render(<App />);
    expect(screen.getAllByRole('list').length).toBeGreaterThan(0);
  })
});
