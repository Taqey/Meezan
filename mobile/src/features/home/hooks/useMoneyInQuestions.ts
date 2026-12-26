import type { PaymentKind } from '@meezan/core/contracts/money/PaymentKind';
import type { SavingsDto } from '@meezan/core/contracts/money/SavingsDto';
import type { Question } from '@/components/wizard/Question';
import type { Answers } from '@/components/wizard/Wizard';
import type { TextKey } from '@/lib/i18n/types';
import type { MoneyFrom } from '@/lib/money/MoneyFrom';
import { around } from '@/lib/format/around';
import { useMoney } from '@/lib/preferences/useMoney';
import { useAccount } from '@/lib/queries/useAccount';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useLocale } from '@/providers/useLocale';

/** What each kind of money usually is, for someone whose usual income is not known yet. */
const AMOUNTS: Record<PaymentKind, readonly number[]> = { salary: [8000, 15000, 25000, 40000], bonus: [1000, 2000, 5000, 10000], job: [1000, 3000, 5000, 10000], ownerDraw: [5000, 10000, 20000, 40000], daily: [200, 400, 600, 1000], other: [500, 1000, 2000, 5000] };
const PARTS: Partial<Record<PaymentKind, readonly number[]>> = { salary: [0.9, 1, 1.1, 1.2], bonus: [0.1, 0.25, 0.5, 1], job: [0.25, 0.5, 0.75, 1], ownerDraw: [0.5, 0.75, 1, 1.25] };
const BORROWED: Record<'loan' | 'card' | 'person', readonly number[]> = { loan: [10000, 25000, 50000, 100000], card: [1000, 3000, 5000, 10000], person: [500, 1000, 3000, 5000] };
const STARTS: readonly PaymentKind[] = ['salary', 'job', 'ownerDraw'];
export const startsMonth = (kind: PaymentKind | undefined): boolean => kind !== undefined && STARTS.includes(kind);

/** Only the sources that fit how this person earns, then only the questions that still matter. */
export function useMoneyInQuestions(left: number, savings: readonly SavingsDto[], fund: number, usualIncome = 0, deficit = 0): (answers: Answers) => Question[] {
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
    { value: 'notIncome', title: t('money.in.notIncome'), note: t('money.in.notIncomeNote') },
  ];
  const own = savings.filter((x) => x.amount > 0);
  const froms = [
    ...(fund > 0 ? [{ value: 'emergency', title: t('money.from.emergency'), note: t('emergency.available', { amount: money(fund) }) }] : []),
    ...(own.length ? [{ value: 'savings', title: t('money.from.savings') }] : []),
    { value: 'loan', title: t('money.from.loan') }, { value: 'card', title: t('money.from.card') }, { value: 'person', title: t('money.from.person') },
  ];
  const day: Question = { key: 'day', kind: 'day', title: t('commitments.q.day'), note: t('commitments.q.dayNote') };
  const months = { kind: 'slider', min: 1, max: 60, step: 1, unit: t('commitments.unit') } as const;
  /** Money that came from somewhere else: where, how much, then how it is paid back when it is borrowed. */
  const notIncome = (a: Answers): Question[] => {
    const from = a.from as MoneyFrom | undefined;
    const account = own.find((x) => x.id === Number(a.account)) ?? own[0];
    const most = from === 'emergency' ? fund : from === 'savings' ? account?.amount : undefined;
    const list: Question[] = [{ key: 'from', kind: 'choice', title: t('money.from.title'), note: t('money.from.note'), options: froms }];
    if (from === 'savings' && own.length > 1) list.push({ key: 'account', kind: 'choice', title: t('emergency.moveFrom'), options: own.map((x) => ({ value: x.id, title: t(`savings.kind.${x.kind}`), note: money(x.amount) })) });
    list.push({ key: 'amount', kind: 'amount', title: t('money.from.amount'), note: most === undefined ? undefined : t('emergency.available', { amount: money(most) }), quick: most !== undefined ? around(most, [0.25, 0.5, 0.75, 1]) : from && from in BORROWED ? BORROWED[from as keyof typeof BORROWED] : undefined });
    if (!from || from === 'emergency' || from === 'savings') return list;
    list.push({ key: 'terms', kind: 'choice', title: t('money.from.terms'), options: [{ value: 'now', title: t('money.from.termsNow') }, { value: 'later', title: t('common.later'), note: t('money.from.termsLater') }] });
    const purpose: Question = { key: 'purpose', kind: 'choice', title: t('purpose.q'), note: t('purpose.optional'), options: [...([1, 2, 3] as const).map((value) => ({ value, title: t(`purpose.${value}`), note: t(`purpose.${value}.note`) })), { value: 0, title: t('common.skip') }] };
    if (a.terms !== 'now') return a.terms ? [...list, purpose] : list;
    if (from === 'loan') {
      list.push({ key: 'every', kind: 'choice', title: t('commitments.q.every'), options: ([1, 3, 0] as const).map((value) => ({ value, title: t(`commitments.every.${value}`) })) });
      list.push({ key: 'repay', kind: 'amount', title: t(a.every === 0 ? 'money.from.repayOnce' : 'commitments.q.amount'), note: t('money.from.repayNote'), quick: around(Number(a.amount ?? 0), a.every === 0 ? [1, 1.1, 1.2, 1.3] : [1 / 24, 1 / 12, 1 / 6, 1 / 3]) });
      if (a.every !== 0) list.push({ key: 'left', ...months, title: t('money.from.payments') });
    }
    if (from === 'card') list.push({ key: 'left', ...months, title: t('money.from.cardMonths') }, { key: 'rate', kind: 'slider', min: 0, max: 60, step: 0.5, unit: '%', title: t('commitments.q.rate'), note: t('commitments.q.rateNote') });
    list.push({ key: 'next', kind: 'month', title: t(from === 'person' ? 'money.from.when' : 'commitments.q.next') }, day, purpose);
    return list;
  };
  const where = [
    { value: 'keep', title: t('money.in.keep'), note: t('money.in.keepNote') }, { value: 'savings', title: t('money.in.toSavings'), note: t('money.in.toSavingsNote') },
    ...(borrowed > 0 ? [{ value: 'debt', title: t('money.in.debt'), note: money(borrowed) }] : []),
  ];
  return (answers) => {
    const { source } = answers;
    if (source === 'notIncome') return [{ key: 'source', kind: 'choice', title: t('money.in.source'), options: sources }, ...notIncome(answers)];
    const kind = source as PaymentKind | undefined;
    const list: Question[] = [
      { key: 'source', kind: 'choice', title: t('money.in.source'), options: sources },
      { key: 'amount', kind: 'amount', title: t('money.in.amount'), note: kind === 'salary' ? t('money.in.amountNote') : undefined, quick: (kind && PARTS[kind] && around(usualIncome, PARTS[kind])) ?? (kind ? AMOUNTS[kind] : undefined) },
    ];
    if (startsMonth(kind)) {
      if (left > 0) list.push({ key: 'leftover', kind: 'choice', title: t('money.in.leftover', { amount: money(left) }), note: t('money.in.where'), options: [{ value: 'savings', title: t('money.in.toSavings') }, { value: 'keep', title: t('money.in.keep') }] });
    } else if (kind && kind !== 'daily') {
      const entered = Number(answers.amount ?? 0);
      if (deficit > 0 && entered > 0 && entered <= deficit) {
        // Skip destination: the entire amount goes toward covering the current deficit.
      } else {
        const note = deficit > 0 && entered > deficit ? t('money.in.deficitRemainder', { deficit: money(deficit), remainder: money(entered - deficit) }) : undefined;
        list.push({ key: 'destination', kind: 'choice', title: t('money.in.where'), note, options: where });
      }
    }
    return list;
  };
}
