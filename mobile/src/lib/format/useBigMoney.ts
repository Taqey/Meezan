import { useCallback } from 'react';
import { useLocale } from '@/providers/useLocale';

/** 87,233,468,524 becomes "87.23 billion". */
export function useBigMoney(): (value: number) => string {
  const { t } = useLocale();
  return useCallback((value: number) => (value >= 1e9 ? t('figures.billion', { n: Math.round(value / 1e7) / 100 }) : t('figures.million', { n: Math.round(value / 1e4) / 100 })), [t]);
}
