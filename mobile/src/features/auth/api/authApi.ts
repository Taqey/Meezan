import type { LoginBody } from '@meezan/core/contracts/account/LoginBody';
import type { LoginResultDto } from '@meezan/core/contracts/account/LoginResultDto';
import type { RegisterBody } from '@meezan/core/contracts/account/RegisterBody';
import type { SessionDto } from '@meezan/core/contracts/account/SessionDto';
import type { TwoFactorLoginBody } from '@meezan/core/contracts/account/TwoFactorLoginBody';
import type { VerifyCodeBody } from '@meezan/core/contracts/account/VerifyCodeBody';
import { api } from '@/lib/apiClient';

export const authApi = {
  register: (body: RegisterBody) => api.post('/auth/register', body),
  verifyEmail: (body: VerifyCodeBody) => api.post<SessionDto>('/auth/verify-email', body),
  resendCode: (email: string) => api.post('/auth/resend-code', { email }),
  login: (body: LoginBody) => api.post<LoginResultDto>('/auth/login', body),
  twoFactor: (body: TwoFactorLoginBody) => api.post<SessionDto>('/auth/2fa/login', body),
  forgot: (email: string) => api.post('/auth/forgot', { email }),
  verifyReset: (body: VerifyCodeBody) => api.post<{ resetToken: string }>('/auth/reset/verify', body),
  reset: (body: { email: string; resetToken: string; password: string }) => api.post<SessionDto>('/auth/reset', body),
};
