import { describe, expect, it } from 'vitest';
import { render, screen } from "@testing-library/react";
import Overview from './Overview';

describe('Overview component', () => {
  it('Has starter pokemon', () => {
    render(<Overview />);
    expect(screen.queryAllByRole('listitem').map(e => e.textContent)).toMatchSnapshot();
  })
});
