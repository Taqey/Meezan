import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { useBigMoney } from '@/lib/format/useBigMoney';
import { isolate } from '@/lib/i18n/isolate';
import type { FigureKey } from './stockFigures';

export function useFigureText(): (key: FigureKey, value: number) => string {
  const big = useBigMoney();
  return (key, value) => (key === 'cap' ? big(value) : key === 'earnings' || key === 'revenue' ? isolate(formatPercent(value, { sign: true })) : isolate(formatNumber(value)));
}
