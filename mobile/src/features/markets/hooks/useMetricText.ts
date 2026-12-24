import type { FundSort } from '@meezan/core/contracts/market/FundSort';
import type { StockRowDto } from '@meezan/core/contracts/market/StockRowDto';
import type { StockSort } from '@meezan/core/contracts/market/StockSort';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { useBigMoney } from '@/lib/format/useBigMoney';
import { isolate } from '@/lib/i18n/isolate';
import { useLocale } from '@/providers/useLocale';

export interface MetricText {
  value: string;
  note: string;
}

/** What a row shows when the list is sorted by something other than today's price. */
export function useMetricText() {
  const { t } = useLocale();
  const big = useBigMoney();
  return {
    stock: (row: StockRowDto, sort: StockSort): MetricText | null => {
      const m = row.metric;
      if (sort === 'size') return { value: m === undefined ? '—' : big(m), note: t('metric.size') };
      if (sort === 'pe') return { value: m === undefined ? '—' : formatNumber(m), note: t('metric.pe') };
      if (sort === 'fairValue') return { value: m === undefined ? '—' : isolate(formatPercent(m, { sign: true })), note: t(m === undefined ? 'metric.fair' : row.fairMethod === 'peg' ? 'metric.fairPeg' : 'metric.fairGraham') };
      return null;
    },
    fund: (metric: number | undefined, sort: FundSort): MetricText | null => {
      const value = metric === undefined ? '—' : sort === 'size' ? big(metric) : formatPercent(metric);
      if (sort === 'drawdown') return { value, note: t('metric.drawdown') };
      if (sort === 'fee') return { value, note: t('metric.fee') };
      return sort === 'size' ? { value, note: t('metric.fundSize') } : null;
    },
  };
}
