import { useCallback } from 'react';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';

/** Month name by number, 0 is January. */
export function useMonthName(): (month: number) => string {
  const { t } = useLocale();
  return useCallback((month: number) => t(`month.${((month % 12) + 12) % 12}` as TextKey), [t]);
}
