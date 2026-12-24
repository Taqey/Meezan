import type { LimitWarningDto } from '@meezan/core/contracts/money/LimitWarningDto';
import { useCallback } from 'react';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';

/** Said after the money is spent, never before. */
export function useWarningText(): (warning: LimitWarningDto) => string {
  const { t } = useLocale();
  const money = useMoney();
  return useCallback((w) => {
    const passed = t(w.code === 'extrasOverLimit' ? 'warning.extras' : w.code === 'essentialsOver80' ? 'warning.essentials' : 'warning.other', { over: money(w.over) });
    // Early in the month the limit can be passed while the savings are still safe.
    return w.savingsExpected < w.savingsTarget ? `${passed} ${t('home.savingsWillBe', { expected: money(w.savingsExpected), target: money(w.savingsTarget) })}` : passed;
  }, [money, t]);
}
