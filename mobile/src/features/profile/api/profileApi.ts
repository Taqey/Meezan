import type { AccountDto } from '@meezan/core/contracts/account/AccountDto';
import type { LegalDocumentDto } from '@meezan/core/contracts/account/LegalDocumentDto';
import type { PersonalDetailsDto } from '@meezan/core/contracts/account/PersonalDetailsDto';
import type { SupportMessageBody } from '@meezan/core/contracts/account/SupportMessageBody';
import type { TwoFactorSetupDto } from '@meezan/core/contracts/account/TwoFactorSetupDto';
import { api } from '@/lib/apiClient';

export type ExportPart = 'expenses' | 'commitments' | 'savings' | 'profile';

export const profileApi = {
  update: (body: PersonalDetailsDto) => api.put<AccountDto>('/me', body),
  remove: (password: string) => api.delete('/me', { password }),
  exportCsv: (parts: readonly ExportPart[]) => api.text('/me/export', { parts: parts.join(',') }),
  countExpenses: async () => (await api.get<{ totalItems: number }>('/money/expenses', { query: { page: 1, pageSize: 1 } })).totalItems,
  changePassword: (body: { current: string; next: string }) => api.post('/auth/password', body),
  startTwoFactor: () => api.post<TwoFactorSetupDto>('/auth/2fa/setup'),
  enableTwoFactor: (code: string) => api.post<{ recoveryCodes: string[] }>('/auth/2fa/enable', { code }),
  disableTwoFactor: (body: { password: string; code: string }) => api.post('/auth/2fa/disable', body),
  support: (body: SupportMessageBody) => api.post('/support', body),
  legal: (kind: LegalDocumentDto['kind'], signal?: AbortSignal) => api.get<LegalDocumentDto>(`/legal/${kind}`, { signal }),
};
