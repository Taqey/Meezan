import { useCallback } from 'react';
import { ApiError } from '@/lib/api/ApiError';
import { useLocale } from '@/providers/useLocale';

/** The server already speaks the user's language; the rest is covered here. */
export function useErrorText(): (error: unknown) => string {
  const { t } = useLocale();
  return useCallback((error: unknown) => (error instanceof ApiError ? (error.status === 0 ? t('state.offlineTitle') : error.message || t('state.errorTitle')) : t('state.errorTitle')), [t]);
}
