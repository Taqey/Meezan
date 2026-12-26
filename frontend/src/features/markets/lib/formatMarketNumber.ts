import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';

export function formatPrice(value?: number | null, decimals = 2): string {
  if (value === undefined || value === null || !Number.isFinite(value)) return '—';
  return new Intl.NumberFormat('en-US', {
    minimumFractionDigits: decimals,
    maximumFractionDigits: decimals,
  }).format(value);
}

export function formatSignedPct(value?: number | null, decimals = 2): string {
  if (value === undefined || value === null || !Number.isFinite(value)) return '—';
  const sign = value > 0 ? '+' : value < 0 ? '−' : '';
  const abs = Math.abs(value).toFixed(decimals);
  return `${sign}${abs}%`;
}

export function formatCompactEgp(value?: number | null): string {
  if (value === undefined || value === null || !Number.isFinite(value)) return '—';
  const abs = Math.abs(value);
  if (abs >= 1_000_000_000) {
    return `${(value / 1_000_000_000).toFixed(2)} مليار`;
  }
  if (abs >= 1_000_000) {
    return `${(value / 1_000_000).toFixed(1)} مليون`;
  }
  return formatPrice(value, 0);
}

export function getChangeTone(value?: number | null): 'positive' | 'negative' | 'neutral' {
  if (value === undefined || value === null || !Number.isFinite(value) || value === 0) {
    return 'neutral';
  }
  return value > 0 ? 'positive' : 'negative';
}

const RANGE_LABELS: Record<ChartRange, string> = {
  day: 'يوم',
  week: 'أسبوع',
  month: 'شهر',
  sixMonths: '6 شهور',
  thisYear: 'السنة دي',
  year: 'سنة',
  threeYears: '3 سنين',
  fiveYears: '5 سنين',
};

export function formatChartRangeLabel(range: ChartRange): string {
  return RANGE_LABELS[range] ?? range;
}
