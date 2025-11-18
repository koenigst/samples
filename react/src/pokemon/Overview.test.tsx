import { describe, expect, it } from 'vitest';
import { render, screen } from "@testing-library/react";
import Overview from './Overview';
import { createRoutesStub, useLocation } from 'react-router';
import userEvent, { type UserEvent } from '@testing-library/user-event';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';

function PathInterceptor() {
  const { pathname, } = useLocation();

  return <p>{pathname}</p>
}

function renderOverview(): { user: UserEvent, } {
  const user = userEvent.setup();
  const Stub = createRoutesStub([
    { path: '/', Component: Overview, },
    { path: '/*', Component: PathInterceptor, },
  ]);

  const queryClient = new QueryClient();
  queryClient.setQueryData(['pokemon',], [{ id: '1', name: 'Raichu', },]);

  render(
    <QueryClientProvider client={queryClient}>
      <Stub initialEntries={['/']} />
    </QueryClientProvider>);

  return { user, };
}

describe('Overview component', () => {
  it('Has pokemon', () => {
    renderOverview();
    expect(screen.queryAllByRole('listitem').map(e => e.textContent)).toContain('Raichu');
  });

  it('Navigate to details', async () => {
    const { user } = renderOverview();
    await user.click(screen.queryAllByRole('link')[0]);
    expect(screen.getByRole('paragraph').innerHTML).toBe('/pokemon/1');
  });
});
