import type { ChartEventDto } from '@meezan/core/contracts/market/ChartEventDto';
import { useCallback } from 'react';
import { perShare } from '@/lib/dividends/perShare';
import { useLocale } from '@/providers/useLocale';

const HELD = 100;

/** What happened to a share on a day, in one line. */
export function useChartEventText(): (event: ChartEventDto) => string {
  const { t } = useLocale();
  return useCallback((e) => (e.kind === 'dividend' ? t('chart.event.dividend', { amount: perShare(e.amount ?? 0) }) : t(e.isApproximate ? 'chart.event.splitAbout' : 'chart.event.split', { n: Math.round(HELD / (e.ratio || 1)) })), [t]);
}
