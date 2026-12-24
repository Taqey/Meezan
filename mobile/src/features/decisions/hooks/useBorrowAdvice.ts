import type { BorrowAdviceInput, BorrowPurpose } from '@meezan/core/tools/BorrowAdviceInput';
import { borrowAdvice } from '@meezan/core/tools/borrowAdvice';
import { canAfford } from '@meezan/core/tools/canAfford';
import { cashOrInstallment } from '@meezan/core/tools/cashOrInstallment';
import { trueLoanRate } from '@meezan/core/tools/trueLoanRate';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { useMoney } from '@/lib/preferences/useMoney';
import type { MyMoney } from '@/lib/queries/useMyMoney';
import { useLocale } from '@/providers/useLocale';
import type { ToolInputs } from './toolInputsStore';
import type { ToolKey } from './toolList';

export interface Advice {
  title: string;
  lines: string[];
  /** Opens the saving goal with these numbers. */
  goal?: { price: number; months: number };
}

const PURPOSES: readonly BorrowPurpose[] = ['need', 'useful', 'extra'];

/** The advice that follows what the money is for, in the person's own numbers. The rule is in core; only the words are here. */
export function useBorrowAdvice(my: MyMoney): (tool: ToolKey, inputs: ToolInputs) => Advice | null {
  const { t, count } = useLocale();
  const money = useMoney();
  return (tool, i) => {
    const purpose = PURPOSES[(i.w ?? 0) - 1];
    const v = (key: string) => i[key] ?? 0;
    const offer = (): Pick<BorrowAdviceInput, 'price' | 'borrow'> | null => {
      if (tool === 'inst') return { price: v('p'), borrow: { monthly: v('m'), extraCost: cashOrInstallment({ price: v('p'), down: v('d'), payment: v('m'), months: v('k') }).extraCost } };
      if (tool === 'loan') { const r = trueLoanRate({ amount: v('a'), flatRate: v('r'), years: v('y'), feePercent: v('e') }); return { price: v('a'), borrow: { monthly: r.payment, extraCost: r.extraPaid } }; }
      if (tool !== 'buy') return null;
      // Something this month's extras or the savings cover needs no advice about borrowing.
      const { verdict } = canAfford({ price: v('p'), monthlyIncome: my.ready ? my.income : 0, monthlySurplus: my.surplus, extrasLeft: my.extrasLeft, freeSavings: my.freeSavings });
      return verdict === 'fromExtras' || verdict === 'fromSavings' || verdict === 'needsIncome' ? null : { price: v('p') };
    };
    const asked = offer();
    if (!purpose || !asked) return null;
    const { price, borrow } = asked;
    const surplus = my.ready ? Math.max(0, my.surplus) : 0;
    const r = borrowAdvice({ purpose, price, borrow, income: my.ready ? my.income : 0, monthlyReserve: my.reserve, surplus, freeSavings: my.freeSavings, emergencyFund: my.usable });
    const months = r.monthsToSave;
    const time = months === undefined ? '' : months > 24 ? t('emergency.about', { time: count('year', Math.round(months / 12)) }) : count('month', months);
    const cost = borrow && borrow.extraCost > 0 ? [t('advice.cost', { amount: money(borrow.extraCost) })] : [];
    const load = borrow && r.loadPercent !== undefined ? [t('advice.load', { amount: money(borrow.monthly), percent: isolate(formatPercent(r.loadPercent, { digits: 0 })) })] : [];
    const fromMonth = borrow && surplus > 0 ? [t('advice.fromMonth', { amount: money(borrow.monthly), surplus: money(surplus) })] : [];
    const save = !my.ready ? [] : months === undefined ? [t('advice.noSurplus')] : months === 0 ? [t('advice.savingsCover')] : [t('advice.save', { time })];
    const heavy = r.isHeavy ? [t('advice.heavy')] : [];
    const goal = months === 0 ? undefined : { price, months: Math.min(120, months ?? 12) };
    switch (r.advice) {
      case 'avoid': return { title: t('advice.avoid'), lines: [...cost, ...fromMonth, ...save], goal };
      case 'wait': return { title: t('advice.wait'), lines: [...cost, ...fromMonth, ...save], goal };
      case 'either': return { title: t('advice.either'), lines: load };
      case 'fromSavings': return { title: t('advice.fromSavings'), lines: [t('advice.leaves', { amount: money(my.freeSavings - price) })] };
      case 'fromEmergency': return { title: t('advice.fromEmergency'), lines: [t('advice.leaves', { amount: money(my.usable - price) })] };
      case 'leastCost': return { title: t('advice.need'), lines: [t('advice.order'), ...load, ...heavy] };
    }
  };
}
