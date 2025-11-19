import { describe, expect, it } from 'vitest';
import { render, screen } from "@testing-library/react";
import userEvent from '@testing-library/user-event';
import Profile from './Profile';
import { UserContext } from './User';

function renderProfile() {
  const user = userEvent.setup();

  let userName = 'initial';
  const userContext: [string, (value: string) => void] = [userName, v => userName = v,];

  render(
    <UserContext value={userContext}>
      <Profile />
    </UserContext>);

  const userNameInput = screen.getByLabelText<HTMLInputElement>('username', { exact: false, });
  const eMailInput = screen.getByLabelText<HTMLInputElement>('e-mail', { exact: false, });
  const submitButton = screen.getByRole('button', { name: 'submit', });

  return { user, userNameInput, eMailInput, submitButton, getUserName: () => userName, };
}

describe('Profile component', () => {
  it('Has initial name', async () => {
    const { userNameInput, } = renderProfile();

    expect(userNameInput.value).toBe('initial');
  });

  it('Changes name', async () => {
    const { user, userNameInput, eMailInput, submitButton, getUserName, } = renderProfile();

    await user.clear(userNameInput);
    await user.type(userNameInput, 'Asterix');
    await user.type(eMailInput, 'asterix@aremorica.fr');
    await user.click(submitButton);

    expect(getUserName()).toBe('Asterix');
  });

  it('Pastes name into input', async () => {
    const { user, userNameInput, } = renderProfile();
    await user.paste('Asterix');
    expect(userNameInput.value).toBe('Asterix');
  });
});
