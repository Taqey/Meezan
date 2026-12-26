import { apiClient } from '@/lib/apiClient';
import type { AdminPermissionsDto } from './adminTypes';

const ACCESS_KEY = 'meezan_access_token';
const REFRESH_KEY = 'meezan_refresh_token';
const USER_KEY = 'meezan_user';

interface LoginSessionPayload {
  accessToken: string;
  refreshToken: string;
  user?: {
    id: string;
    email: string;
    fullName?: string;
    role?: string;
  };
}

interface LoginResponseDto {
  session?: LoginSessionPayload | null;
  challengeToken?: string | null;
  emailUnverified?: boolean | null;
}

export const adminAuthApi = {
  hasStoredSession(): boolean {
    if (typeof window === 'undefined') return false;
    return Boolean(localStorage.getItem(ACCESS_KEY));
  },

  clearSession(): void {
    if (typeof window === 'undefined') return;
    localStorage.removeItem(ACCESS_KEY);
    localStorage.removeItem(REFRESH_KEY);
    localStorage.removeItem(USER_KEY);
    apiClient.clearGetCache();
  },

  async login(email: string, password: string): Promise<void> {
    const result = await apiClient.request<LoginResponseDto>('/api/v1/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email: email.trim(), password }),
    });

    if (result.emailUnverified) {
      throw new Error('لازم تأكّد البريد الإلكتروني الأول قبل الدخول.');
    }
    if (result.challengeToken) {
      throw new Error('الحساب ده مفعّل عليه التحقق بخطوتين (2FA).');
    }
    if (!result.session?.accessToken) {
      throw new Error('تعذّر بدء جلسة الإدارة. حاول مرة تانية.');
    }

    if (typeof window !== 'undefined') {
      localStorage.setItem(ACCESS_KEY, result.session.accessToken);
      localStorage.setItem(REFRESH_KEY, result.session.refreshToken ?? '');
      localStorage.setItem(
        USER_KEY,
        JSON.stringify(
          result.session.user ?? {
            id: '',
            email: email.trim(),
          }
        )
      );
    }
  },

  async getMyPermissions(): Promise<AdminPermissionsDto> {
    return apiClient.request<AdminPermissionsDto>('/api/v1/admin/me/permissions', {
      auth: true,
      skipCache: true,
    });
  },
};
