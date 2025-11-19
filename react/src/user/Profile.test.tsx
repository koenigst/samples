import { describe, expect, it } from 'vitest';
import { render, screen } from "@testing-library/react";
import userEvent from '@testing-library/user-event';
import Profile from './Profile';

describe('Profile component', () => {
  it('Shows changed name', async () => {
    const user = userEvent.setup();
    render(<Profile />);
    const usernameInput = screen.getByLabelText('username', { exact: false, });
    const emailInput = screen.getByLabelText('e-mail', { exact: false, });
    const submitButton = screen.getByRole('button', { name: 'submit', });
    await user.type(usernameInput, 'Asterix');
    await user.type(emailInput, 'asterix@aremorica.fr');
    await user.click(submitButton);
    const greeting = screen.getByText('Hello,', { exact: false, });
    expect(greeting.outerHTML).toContain('Asterix');
  });
  
  it('Pastes name into input', async () => {
    const user = userEvent.setup();
    render(<Profile />);
    const usernameInput = screen.getByLabelText<HTMLInputElement>('username', { exact: false, });
    await user.paste('Asterix');
    expect(usernameInput.value).toBe('Asterix');
  });
});
