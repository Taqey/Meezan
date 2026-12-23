import type { CommitmentType } from '@meezan/core/contracts/money/CommitmentType';
import type { Answer, Question } from '@/components/wizard/Question';
import { monthDay } from '@/lib/dates/monthDay';
import { useDates } from '@/lib/dates/useDates';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import type { TextKey } from '@/lib/i18n/types';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { commitmentKinds } from './commitmentKinds';

/** The short label and the value of an answer on the review page. */
export function useAnswerText(type: CommitmentType) {
  const { t } = useLocale();
  const dates = useDates();
  const money = useMoney();
  const { family } = commitmentKinds[type];
  const label = (key: string): string => {
    const name = family === 'dated' && key === 'amount' ? 'need' : family === 'dated' && key === 'next' ? 'when' : family === 'card' && key === 'cash' ? 'card' : family === 'gameya' && key === 'day' ? 'gameyaDay' : key === 'paid' ? 'paidThisMonth' : key;
    return t(`commitments.l.${name}` as TextKey);
  };
  const value = (q: Question, answer: Answer | undefined): string => {
    const n = Number(answer ?? 0);
    if (q.kind === 'month') return dates.monthYear(monthDay(n));
    if (q.kind === 'day') return n ? t('commitments.dayOf', { n }) : t('common.notWritten');
    if (q.kind === 'slider') return q.unit === '%' ? (n ? formatPercent(n) : t('common.notWritten')) : formatNumber(n);
    if (q.kind === 'choice') return q.options.find((o) => o.value === answer)?.title ?? t('common.notWritten');
    return q.kind === 'text' ? String(answer ?? '') : money(n);
  };
  return { label, value };
}
