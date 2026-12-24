import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { act, renderHook } from '@testing-library/react-native';
import type { ReactNode } from 'react';
import { authApi } from '@/features/auth/api/authApi';
import { pickGoogleAccount } from '@/features/auth/api/pickGoogleAccount';
import { useGoogleLogin } from '@/features/auth/hooks/useGoogleLogin';
import { useAuthFlow } from '@/features/auth/hooks/authFlowStore';
import { useSession } from '@/lib/session/sessionStore';

const mockPush = jest.fn();
jest.mock('expo-router', () => ({ router: { push: (to: string) => mockPush(to), replace: jest.fn(), canDismiss: () => false } }));
jest.mock('@/features/auth/api/pickGoogleAccount', () => ({ pickGoogleAccount: jest.fn() }));

const picked = pickGoogleAccount as jest.Mock;
const wrapper = ({ children }: { children: ReactNode }) => <QueryClientProvider client={new QueryClient()}>{children}</QueryClientProvider>;
const press = async () => { const { result } = await renderHook(() => useGoogleLogin(), { wrapper }); await act(() => result.current.start()); };

describe('Google sign-in', () => {
  const google = jest.spyOn(authApi, 'google');
  const save = jest.spyOn(useSession.getState(), 'save').mockImplementation(() => undefined);
  beforeEach(() => { jest.clearAllMocks(); picked.mockResolvedValue('token'); });

  it('opens the session the server gives for the token', async () => {
    const session = { accessToken: 'a', refreshToken: 'r', expiresAt: '2026-12-24T10:00:00Z', needsDetails: true as const };
    google.mockResolvedValue({ session });
    await press();
    expect(google).toHaveBeenCalledWith({ idToken: 'token' });
    expect(save).toHaveBeenCalledWith(session);
  });
  it('asks for the second step when the account has one', async () => {
    google.mockResolvedValue({ challengeToken: 'c' });
    await press();
    expect(useAuthFlow.getState().challengeToken).toBe('c');
    expect(mockPush).toHaveBeenCalledWith('/two-factor');
  });
  it('does nothing when the picker is closed', async () => {
    picked.mockResolvedValue(null);
    await press();
    expect(google).not.toHaveBeenCalled();
  });
});
