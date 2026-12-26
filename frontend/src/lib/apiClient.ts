import type { AuthSession } from '@meezan/core/api/AuthSession';
import { createApiClient } from '@meezan/core/api/createApiClient';
import type { TokenStorage } from '@meezan/core/api/TokenStorage';

const ACCESS_KEY = 'meezan_access_token';
const REFRESH_KEY = 'meezan_refresh_token';
const USER_KEY = 'meezan_user';

const browserTokenStorage: TokenStorage = {
  getSession(): AuthSession | null {
    if (typeof window === 'undefined') return null;
    try {
      const accessToken = localStorage.getItem(ACCESS_KEY);
      const refreshToken = localStorage.getItem(REFRESH_KEY);
      const rawUser = localStorage.getItem(USER_KEY);
      if (!accessToken || !refreshToken || !rawUser) return null;
      return {
        accessToken,
        refreshToken,
        user: JSON.parse(rawUser) as AuthSession['user'],
      };
    } catch {
      return null;
    }
  },
  setSession(session: AuthSession | null): void {
    if (typeof window === 'undefined') return;
    if (!session) {
      localStorage.removeItem(ACCESS_KEY);
      localStorage.removeItem(REFRESH_KEY);
      localStorage.removeItem(USER_KEY);
      return;
    }
    localStorage.setItem(ACCESS_KEY, session.accessToken);
    localStorage.setItem(REFRESH_KEY, session.refreshToken);
    localStorage.setItem(USER_KEY, JSON.stringify(session.user));
  },
};

export const API_BASE_URL =
  typeof window !== 'undefined'
    ? ''
    : (process.env.NEXT_PUBLIC_API_URL || 'https://meezaan.runasp.net');

export const apiClient = createApiClient(API_BASE_URL, browserTokenStorage);
