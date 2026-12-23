import { useCallback } from 'react';
import { formatNumber } from '@/lib/format/formatNumber';
import { isolate } from '@/lib/i18n/isolate';
import { usePreferences } from './preferencesStore';

/** Writes a personal amount, rounded to the pound, or dots when the user hides amounts. */
export function useMoney(): (value: number) => string {
  const hidden = usePreferences((s) => s.hideAmounts);
  return useCallback((value: number) => (hidden ? '••••' : isolate(formatNumber(Math.round(value)))), [hidden]);
}
