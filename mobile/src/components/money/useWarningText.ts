import type { LimitWarningDto } from '@meezan/core/contracts/money/LimitWarningDto';
import { useCallback } from 'react';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';

export function useWarningText(): (warning: LimitWarningDto) => string {
  const { t } = useLocale();
  const money = useMoney();
  return useCallback((w) => t(w.code === 'extrasOverLimit' ? 'warning.extras' : w.code === 'essentialsOver80' ? 'warning.essentials' : 'warning.other', { over: money(w.over), expected: money(w.savingsExpected), target: money(w.savingsTarget) }), [money, t]);
}
