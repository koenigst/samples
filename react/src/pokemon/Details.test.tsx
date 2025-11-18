import { describe, expect, it } from 'vitest';
import { render, screen } from "@testing-library/react";
import { createRoutesStub } from 'react-router';
import Details from './Details';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';

function renderDetails(id: string, name: string | null = null) {
  const Stub = createRoutesStub([
    { path: '/:id', Component: Details, },
  ]);

  const queryClient = new QueryClient();
  queryClient.setQueryData(['pokemon', id], name ? { id, name, } : null);

  render(
    <QueryClientProvider client={queryClient}>
      <Stub initialEntries={[`/${id}`]} />
    </QueryClientProvider>);
}

describe('Details component', () => {
  it('Known pokemon', () => {
    renderDetails('1', 'Raichu');
    expect(screen.getByRole('paragraph').innerHTML).toBe('Raichu');
  })

  it('Unknown pokemon', () => {
    renderDetails('other');
    expect(screen.getByRole('paragraph').innerHTML).toBe('unknown');
  })
});
