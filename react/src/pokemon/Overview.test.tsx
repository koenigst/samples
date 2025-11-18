import { describe, expect, it } from 'vitest';
import { render, screen } from "@testing-library/react";
import Overview from './Overview';
import { createRoutesStub, useLocation } from 'react-router';
import userEvent from '@testing-library/user-event';

function PathInterceptor() {
  const { pathname, } = useLocation();

  return <p>{pathname}</p>
}

describe('Overview component', () => {
  it('Has starter pokemon', () => {
    const Stub = createRoutesStub([
      { path: '/', Component: Overview, },
    ]);

    render(<Stub initialEntries={['/']} />);
    expect(screen.queryAllByRole('listitem').map(e => e.textContent)).toMatchSnapshot();
  });

  it('Navigate to details', async () => {
    const user = userEvent.setup();
    const Stub = createRoutesStub([
      { path: '/', Component: Overview, },
      { path: '/*', Component: PathInterceptor, },
    ]);

    render(<Stub initialEntries={['/']} />);
    await user.click(screen.queryAllByRole('link')[0]);
    expect(screen.getByRole('paragraph').innerHTML).toBe('/pokemon/1');
  });
});
