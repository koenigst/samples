import { describe, expect, it } from 'vitest';
import { render, screen } from "@testing-library/react";
import { createRoutesStub } from 'react-router';
import Details from './Details';

describe('Details component', () => {
  it('Known pokemon', () => {
    const Stub = createRoutesStub([
      { path: '/:id', Component: Details, }
    ]);

    render(<Stub initialEntries={['/1']} />);
    expect(screen.getByRole('paragraph').innerHTML).toBe('Charmander');
  })

  it('Unknown pokemon', () => {
    const Stub = createRoutesStub([
      { path: '/:id', Component: Details, }
    ]);

    render(<Stub initialEntries={['/unknown']} />);
    expect(screen.getByRole('paragraph').innerHTML).toBe('unknown');
  })
});
