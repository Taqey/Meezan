import type { AlertDto } from '@meezan/core/contracts/account/AlertDto';
import { formatNumber } from '@/lib/format/formatNumber';
import { isolate } from '@/lib/i18n/isolate';
import { useLocale } from '@/providers/useLocale';

export function useAlertText(): (alert: Pick<AlertDto, 'rule' | 'threshold'>) => string {
  const { t } = useLocale();
  return ({ rule, threshold = 0 }) => {
    const price = isolate(formatNumber(threshold));
    if (rule === 'priceAbove') return t('alerts.above', { price });
    return rule === 'priceBelow' ? t('alerts.below', { price }) : t(`alerts.${rule}`);
  };
}
