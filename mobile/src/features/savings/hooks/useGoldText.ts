import type { SavingsBody } from '@meezan/core/contracts/money/SavingsBody';
import { formatNumber } from '@/lib/format/formatNumber';
import { isolate } from '@/lib/i18n/isolate';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { useLocale } from '@/providers/useLocale';

/** The weight of gold in words. A weight is as personal as an amount, so it hides with the amounts. */
export function useGoldText() {
  const { t } = useLocale();
  const hidden = usePreferences((s) => s.hideAmounts);
  const weight = (x: SavingsBody) => t('gold.grams', { n: hidden ? '••••' : isolate(formatNumber(x.grams ?? 0, 3)) });
  return {
    weight,
    /** "20 grams of 18, worn" */
    short: (x: SavingsBody) => [x.grams === undefined ? '' : t('gold.weightKarat', { weight: weight(x), n: x.karat ?? 21 }), x.isForWearing ? t('gold.worn') : ''].filter(Boolean).join('، '),
  };
}
