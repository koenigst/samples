import { describe, expect, it } from 'vitest';
import { render, screen } from "@testing-library/react";
import userEvent from '@testing-library/user-event';
import Profile from './Profile';

describe('Profile component', () => {
  it('Shows changed name', async () => {
    const user = userEvent.setup();
    render(<Profile />);
    const usernameInput = screen.getByLabelText('username', { exact: false, });
    await user.clear(usernameInput);
    await user.type(usernameInput, 'Asterix')
    const greeting = screen.getByText('Hello,', { exact: false, });
    expect(greeting.outerHTML).toContain('Asterix');
  })
});
