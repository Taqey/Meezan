import type { PaymentKind } from '@meezan/core/contracts/money/PaymentKind';
import type { Question } from '@/components/wizard/Question';
import type { Answers } from '@/components/wizard/Wizard';
import type { TextKey } from '@/lib/i18n/types';
import { useMoney } from '@/lib/preferences/useMoney';
import { useAccount } from '@/lib/queries/useAccount';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useLocale } from '@/providers/useLocale';

const STARTS: readonly PaymentKind[] = ['salary', 'job', 'ownerDraw'];
export const startsMonth = (kind: PaymentKind | undefined): boolean => kind !== undefined && STARTS.includes(kind);

/** Only the sources that fit how this person earns, then only the questions that still matter. */
export function useMoneyInQuestions(left: number): (answers: Answers) => Question[] {
  const { t } = useLocale();
  const money = useMoney();
  const kinds = useAccount().data?.details?.incomeKinds ?? ['salary'];
  const borrowed = (useCommitments().data?.items ?? []).filter((x) => x.type === 'borrowed').reduce((sum, x) => sum + x.amount * (x.paymentsLeft ?? 0), 0);
  const option = (value: PaymentKind, note: TextKey) => ({ value, title: t(`money.in.kind.${value}`), note: t(note) });
  const sources = [
    ...(kinds.includes('salary') || !kinds.length ? [option('salary', 'money.in.note.newMonth'), option('bonus', 'money.in.note.bonus')] : []),
    ...(kinds.includes('freelance') ? [option('job', 'money.in.note.newMonth')] : []),
    ...(kinds.includes('business') ? [option('ownerDraw', 'money.in.note.newMonth')] : []),
    ...(kinds.includes('daily') ? [option('daily', 'money.in.note.daily')] : []),
    option('other', 'money.in.note.other'),
  ];
  const where = [
    { value: 'keep', title: t('money.in.keep'), note: t('money.in.keepNote') }, { value: 'savings', title: t('money.in.toSavings'), note: t('money.in.toSavingsNote') },
    ...(borrowed > 0 ? [{ value: 'debt', title: t('money.in.debt'), note: money(borrowed) }] : []),
  ];
  return ({ source }) => {
    const kind = source as PaymentKind | undefined;
    const list: Question[] = [
      { key: 'source', kind: 'choice', title: t('money.in.source'), options: sources },
      { key: 'amount', kind: 'amount', title: t('money.in.amount'), note: kind === 'salary' ? t('money.in.amountNote') : undefined, quick: [1000, 3000, 5000, 10000] },
    ];
    if (startsMonth(kind)) {
      if (left > 0) list.push({ key: 'leftover', kind: 'choice', title: t('money.in.leftover', { amount: money(left) }), note: t('money.in.where'), options: [{ value: 'savings', title: t('money.in.toSavings') }, { value: 'keep', title: t('money.in.keep') }] });
    } else if (kind && kind !== 'daily') list.push({ key: 'destination', kind: 'choice', title: t('money.in.where'), options: where });
    return list;
  };
}
