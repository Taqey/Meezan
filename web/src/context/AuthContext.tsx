'use client';

import React, { createContext, useCallback, useContext, useEffect, useState } from 'react';
import {
  apiFetch,
  getStoredSession,
  saveStoredSession,
  type AuthSession,
  type AuthUser,
} from '@/lib/api';

export type LoginResult =
  | { requiresTwoFactor: false; user: AuthUser }
  | { requiresTwoFactor: true; challengeToken: string; hasPhone: boolean; hasEmail: boolean };

interface AuthContextValue {
  user: AuthUser | null;
  loading: boolean;
  isAdmin: boolean;
  login: (email: string, password: string) => Promise<LoginResult>;
  completeTwoFactorLogin: (challengeToken: string, code: string, method?: 'totp' | 'email' | 'phone') => Promise<AuthUser>;
  register: (email: string, password: string, fullName: string, phoneNumber?: string) => Promise<AuthUser>;
  setSession: (session: AuthSession) => AuthUser;
  refreshUser: () => Promise<AuthUser | null>;
  logout: () => Promise<void>;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const stored = getStoredSession();
    if (stored?.user) {
      setUser(stored.user);
    }
    setLoading(false);
  }, []);

  const applySession = useCallback((session: AuthSession): AuthUser => {
    saveStoredSession(session);
    setUser(session.user);
    return session.user;
  }, []);

  const login = useCallback(async (email: string, password: string): Promise<LoginResult> => {
    const data = await apiFetch<
      | { requiresTwoFactor: true; challengeToken: string; hasPhone?: boolean; hasEmail?: boolean }
      | { requiresTwoFactor?: false; accessToken: string; refreshToken: string; user: AuthUser }
    >('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    });

    if ('requiresTwoFactor' in data && data.requiresTwoFactor) {
      return {
        requiresTwoFactor: true,
        challengeToken: data.challengeToken,
        hasPhone: Boolean(data.hasPhone),
        hasEmail: data.hasEmail !== false,
      };
    }

    const sessionData = data as { accessToken: string; refreshToken: string; user: AuthUser };
    const u = applySession({
      accessToken: sessionData.accessToken,
      refreshToken: sessionData.refreshToken,
      user: sessionData.user,
    });
    return { requiresTwoFactor: false, user: u };
  }, [applySession]);

  const completeTwoFactorLogin = useCallback(
    async (challengeToken: string, code: string, method: 'totp' | 'email' | 'phone' = 'totp'): Promise<AuthUser> => {
      const data = await apiFetch<{
        accessToken: string;
        refreshToken: string;
        user: AuthUser;
      }>('/api/auth/2fa/verify-login', {
        method: 'POST',
        body: JSON.stringify({ challengeToken, code, method }),
      });
      return applySession({
        accessToken: data.accessToken,
        refreshToken: data.refreshToken,
        user: data.user,
      });
    },
    [applySession]
  );

  const register = useCallback(
    async (email: string, password: string, fullName: string, phoneNumber?: string): Promise<AuthUser> => {
      const data = await apiFetch<{
        accessToken: string;
        refreshToken: string;
        user: AuthUser;
      }>('/api/auth/register', {
        method: 'POST',
        body: JSON.stringify({
          email,
          password,
          fullName,
          phoneNumber: phoneNumber?.trim() || null,
        }),
      });
      return applySession({
        accessToken: data.accessToken,
        refreshToken: data.refreshToken,
        user: data.user,
      });
    },
    [applySession]
  );

  const refreshUser = useCallback(async (): Promise<AuthUser | null> => {
    const stored = getStoredSession();
    if (!stored) return null;
    try {
      const me = await apiFetch<AuthUser>('/api/auth/me', { auth: true });
      applySession({ ...stored, user: me });
      return me;
    } catch {
      return stored.user;
    }
  }, [applySession]);

  const logout = useCallback(async () => {
    const stored = getStoredSession();
    try {
      if (stored?.refreshToken) {
        await apiFetch('/api/auth/logout', {
          method: 'POST',
          body: JSON.stringify({ refreshToken: stored.refreshToken }),
        });
      }
    } catch {
      // ignore network error on logout
    } finally {
      saveStoredSession(null);
      setUser(null);
    }
  }, []);

  const isAdmin = Boolean(user?.roles?.includes('Admin'));

  return (
    <AuthContext.Provider
      value={{
        user,
        loading,
        isAdmin,
        login,
        completeTwoFactorLogin,
        register,
        setSession: applySession,
        refreshUser,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used inside AuthProvider');
  return ctx;
}
