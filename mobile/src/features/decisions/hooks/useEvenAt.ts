import { useDates } from '@/lib/dates/useDates';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import type { MyMoney } from '@/lib/queries/useMyMoney';
import { useLocale } from '@/providers/useLocale';
import type { ToolResult } from './toolResult';

/** For a rise nobody can know: the yearly rise above which one side wins, with today's inflation beside it to measure against. */
export function useEvenAt(my: MyMoney): (needed: number | null, wins: string, better: string, anyway: string) => Omit<ToolResult, 'facts'> {
  const { t } = useLocale();
  const dates = useDates();
  const inflation = my.assumptions?.rates.inflation;
  return (needed, wins, better, anyway) => {
    if (needed === null || needed <= 0) return { title: better, answer: t('tool.buy.yes'), note: anyway };
    const beside = inflation && t('decisions.yardstick', { rate: isolate(formatPercent(inflation.value)), date: dates.full(inflation.on) });
    return { title: wins, value: Math.round(needed * 10) / 10, suffix: '%', plain: true, note: beside };
  };
}
