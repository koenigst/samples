import { describe, expect, it } from 'vitest';
import { render, screen } from "@testing-library/react";
import { createRoutesStub } from 'react-router';
import Details from './Details';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { PokemonCounterContext, type PokemonCounterAction } from './Counter';

function renderDetails(id: string, name: string | null = null) {
  const Stub = createRoutesStub([
    { path: '/:id', Component: Details, },
  ]);

  const queryClient = new QueryClient();
  queryClient.setQueryData(['pokemon', id], name ? { id, name, } : null);

  const actions: PokemonCounterAction[] = [];

  render(
    <QueryClientProvider client={queryClient}>
      <PokemonCounterContext value={[[], (action: PokemonCounterAction) => actions.push(action)]}>
        <Stub initialEntries={[`/${id}`]} />
      </PokemonCounterContext>
    </QueryClientProvider>);

  return {
    getActions: () => actions,
  }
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

  it('Visit adds to pokemon counter', () => {
    const { getActions, } = renderDetails('1', 'Raichu');
    expect(getActions()).toContainEqual({ type: 'add', id: '1', });
  })
});
