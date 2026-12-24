import type { CommitmentType } from '@meezan/core/contracts/money/CommitmentType';
import type { Question } from '@/components/wizard/Question';
import type { Answers } from '@/components/wizard/Wizard';
import { useLocale } from '@/providers/useLocale';
import { around } from '@/lib/format/around';
import { commitmentKinds } from './commitmentKinds';

/** What one payment of each kind usually is in Egypt. */
const PAYMENT: Record<CommitmentType, readonly number[]> = {
  school: [5000, 15000, 30000, 60000], gameya: [500, 1000, 2000, 5000], mobile: [500, 1000, 1500, 2500], appliances: [500, 1000, 2000, 3000], fittings: [1000, 2000, 3000, 5000], car: [3000, 5000, 8000, 12000],
  flat: [10000, 25000, 50000, 100000], loan: [1000, 2500, 5000, 8000], creditCard: [500, 1000, 2000, 5000], borrowed: [500, 1000, 2000, 5000],
  carLicence: [1000, 2000, 3000, 5000], insurance: [5000, 10000, 20000, 30000], eid: [1000, 2000, 4000, 6000], ramadan: [2000, 3000, 5000, 8000], summer: [5000, 10000, 20000, 30000], other: [500, 1000, 3000, 5000],
};
export const PERIODS = [1, 3, 6, 12, 0] as const;

/** The questions follow the type and the answers so far, so nothing is asked that does not matter. */
export function useCommitmentQuestions(type: CommitmentType): (answers: Answers) => Question[] {
  const { t } = useLocale();
  const { family } = commitmentKinds[type];
  const percent = { kind: 'slider', min: 0, max: 60, step: 0.5, unit: '%' } as const;
  const payments = { kind: 'slider', min: 1, max: 120, step: 1, unit: t('commitments.unit') } as const;
  const day: Question = { key: 'day', kind: 'day', title: t('commitments.q.day'), note: t('commitments.q.dayNote') };
  if (family === 'gameya') {
    return (a) => [
      { key: 'amount', kind: 'amount', title: t('commitments.q.payMonthly'), quick: PAYMENT[type] },
      { key: 'start', kind: 'month', title: t('commitments.q.start') },
      { key: 'day', kind: 'day', title: t('commitments.q.gameyaDay') },
      { key: 'payout', kind: 'amount', title: t('commitments.q.payout'), note: t('commitments.q.payoutNote'), quick: around(Number(a.amount ?? 0), [6, 10, 12, 20]) },
      { key: 'payoutMonth', kind: 'month', title: t('commitments.q.payoutMonth') },
      { key: 'paid', kind: 'choice', title: t('commitments.q.paidThisMonth'), options: [{ value: 'yes', title: t('common.yes') }, { value: 'no', title: t('commitments.notYet') }] },
    ];
  }
  if (family === 'card') {
    return (a) => [
      { key: 'amount', kind: 'amount', title: t('commitments.q.payMonthly'), quick: PAYMENT[type] },
      { key: 'cash', kind: 'amount', title: t('commitments.q.card'), quick: around(Number(a.amount ?? 0), [5, 10, 20, 30]), zeroOk: true },
      { key: 'next', kind: 'month', title: t('commitments.q.next') },
      day,
      { key: 'rate', ...percent, title: t('commitments.q.rate'), note: t('commitments.q.rateNote') },
    ];
  }
  const dated = family === 'dated';
  return (a) => {
    const list: Question[] = [];
    if (type === 'other') list.push({ key: 'name', kind: 'text', title: t('commitments.q.name'), label: t('commitments.l.name') });
    list.push(
      { key: 'amount', kind: 'amount', title: t(dated ? 'commitments.q.need' : 'commitments.q.amount'), quick: PAYMENT[type] },
      { key: 'every', kind: 'choice', title: t('commitments.q.every'), options: PERIODS.map((value) => ({ value, title: t(`commitments.every.${value}`) })) },
      { key: 'next', kind: 'month', title: t(dated ? 'commitments.q.when' : 'commitments.q.next') },
      day,
    );
    if (!dated) {
      if (a.every !== 0) list.push({ key: 'left', ...payments, title: t('commitments.q.left') });
      list.push({ key: 'interest', kind: 'choice', title: t('commitments.q.interest'), options: [{ value: 'no', title: t('common.no') }, { value: 'yes', title: t('commitments.q.interestYes') }, { value: 'calc', title: t('commitments.q.interestCalc'), note: t('commitments.q.interestCalcNote') }] });
      if (a.interest === 'yes') list.push({ key: 'rate', ...percent, title: t('commitments.q.rate') });
      if (a.interest === 'calc') list.push({ key: 'cash', kind: 'amount', title: t('commitments.q.cash'), note: t('commitments.q.cashNote'), quick: around(Number(a.amount ?? 0) * Number(a.left ?? 0), [0.6, 0.7, 0.8, 0.9]) }, { key: 'total', ...payments, title: t('commitments.q.total') });
    }
    if (a.every !== 1) list.push({ key: 'have', kind: 'amount', title: t('commitments.q.have'), note: t('commitments.q.haveNote'), quick: around(Number(a.amount ?? 0), [0.25, 0.5, 0.75, 1]), zeroOk: true });
    return list;
  };
}
