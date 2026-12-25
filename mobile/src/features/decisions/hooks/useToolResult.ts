import { breakCertificate } from '@meezan/core/tools/breakCertificate';
import { canAfford } from '@meezan/core/tools/canAfford';
import { cashOrInstallment } from '@meezan/core/tools/cashOrInstallment';
import { debtPayoff } from '@meezan/core/tools/debtPayoff';
import { financialIndependence } from '@meezan/core/tools/financialIndependence';
import { gameyaOrSave } from '@meezan/core/tools/gameyaOrSave';
import { goalSaving } from '@meezan/core/tools/goalSaving';
import { inflationErosion } from '@meezan/core/tools/inflationErosion';
import { rentOrBuy } from '@meezan/core/tools/rentOrBuy';
import { trueLoanRate } from '@meezan/core/tools/trueLoanRate';
import { zakat } from '@meezan/core/tools/zakat';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { useLocale } from '@/providers/useLocale';
import type { ToolInputs } from './toolInputsStore';
import type { ToolKey } from './toolList';
import type { ToolResult } from './toolResult';
import { useEvenAt } from './useEvenAt';
import { useMoreResults } from './useMoreResults';
import type { MyMoney } from '@/lib/queries/useMyMoney';

/** The share of the capital that can be spent every year. A rule from US studies, named in the result. */
const WITHDRAWAL = 4;

/** Turns the shared engines' numbers into one sentence, one figure and a few facts. */
export function useToolResult(my: MyMoney): (tool: ToolKey, inputs: ToolInputs) => ToolResult {
  const { t, count } = useLocale();
  const more = useMoreResults(my);
  const evenAt = useEvenAt(my);
  const n = (v: number) => isolate(formatNumber(Math.round(v)));
  const p = (v: number) => isolate(formatPercent(v, { digits: 1 }));
  return (tool, i) => {
    const v = (key: string) => i[key] ?? 0;
    switch (tool) {
      default: return more(tool, i);
      case 'inst': {
        const r = cashOrInstallment({ price: v('p'), down: v('d'), payment: v('m'), months: v('k') });
        const total: [string, string] = [t('tool.inst.total'), n(r.totalPaid)];
        if (r.extraCost <= 0) return { title: t('tool.inst.none'), value: 0, note: t('tool.inst.noneNote'), facts: [total] };
        return { title: t('tool.inst.more'), value: r.extraCost, bad: true, note: r.yearlyRate ? t('tool.inst.rate', { n: p(r.yearlyRate) }) : undefined, facts: [total, ...(my.income ? [[t('tool.inst.share'), p((v('m') / my.income) * 100)] as [string, string]] : [])] };
      }
      case 'loan': {
        const r = trueLoanRate({ amount: v('a'), flatRate: v('r'), years: v('y'), feePercent: v('e') });
        return { title: t('tool.loan.true'), value: Math.round(r.trueRate * 10) / 10, suffix: '%', bad: true, note: t('tool.loan.written', { n: p(v('r')) }), facts: [[t('tool.loan.payment'), n(r.payment)], [t('tool.loan.extra'), n(r.extraPaid)]] };
      }
      case 'buy': {
        const r = canAfford({ price: v('p'), monthlyIncome: my.ready ? my.income : 0, monthlySurplus: my.surplus, extrasLeft: my.extrasLeft, freeSavings: my.freeSavings });
        if (r.verdict === 'needsIncome') return { title: t('tool.buy.need'), value: 0, note: t('tool.buy.needNote'), facts: [] };
        const months = r.months ?? 0;
        const time = months > 24 ? t('emergency.about', { time: count('year', Math.round(months / 12)) }) : count('month', months);
        const says = {
          fromExtras: ['tool.buy.yes', t('tool.buy.fromExtras', { n: n(r.leftAfter ?? 0) })], fromSavings: ['tool.buy.yes', t('tool.buy.fromSavings')], later: ['tool.buy.later', t('tool.buy.laterNote', { time })], tooFar: ['tool.buy.no', t('tool.buy.tooFar')], no: ['tool.buy.no', t('tool.buy.noNote')],
        } as const;
        const [answer, note] = says[r.verdict];
        return { title: t('tool.buy.answer'), answer: t(answer), note, bad: answer !== 'tool.buy.yes', facts: [[t('tool.buy.work'), t('tool.buy.days', { n: Math.round((r.workDays ?? 0) * 10) / 10 })], [t('tool.buy.share'), p(r.incomePercent ?? 0)], [t('tool.buy.extras'), n(my.extrasLeft)]] };
      }
      case 'debt': {
        const r = debtPayoff({ balance: v('a'), yearlyRate: v('r'), payment: v('m'), extra: v('x') });
        if (r.neverEnds) return { title: t('tool.debt.never'), value: Math.ceil(r.monthlyInterest), unit: t('common.pounds'), bad: true, note: t('tool.debt.neverNote'), facts: [] };
        return { title: t('tool.debt.after'), value: r.months ?? 0, unit: t('decisions.unit.months'), note: v('x') ? t('tool.debt.faster', { time: count('month', r.monthsWithExtra ?? 0) }) : undefined, facts: [[t('tool.debt.interest'), n(r.interest ?? 0)], ...(v('x') ? [[t('tool.debt.saved'), n(r.interestSaved ?? 0)] as [string, string]] : [])] };
      }
      case 'cert': {
        const r = breakCertificate({ amount: v('a'), rate: v('r'), monthsLeft: v('m'), refund: v('b'), newRate: v('w') });
        const lost: [string, string][] = r.lost > 0 ? [[t('tool.cert.lost'), n(r.lost)]] : [];
        return { title: t(r.difference > 0 ? 'tool.cert.breakWins' : 'tool.cert.keepWins'), value: Math.abs(r.difference), note: r.rateNeeded !== undefined && r.rateNeeded > 0 ? t('tool.cert.needed', { n: p(r.rateNeeded) }) : t('tool.cert.until'), facts: [[t('tool.cert.keepGain'), n(r.keepGain)], [t('tool.cert.breakGain'), n(r.breakGain)], ...lost] };
      }
      case 'rent': {
        const r = rentOrBuy({ price: v('p'), monthlyRent: v('m'), returnPercent: v('r') });
        const facts: [string, string][] = [[t('tool.rent.saved'), n(r.rentSaved)], [t('tool.rent.rentGain'), n(r.rentGain)], [t('tool.rent.yield'), p(r.rentYield)]];
        return { ...evenAt(r.growthNeeded, t('tool.rent.wins'), t('tool.rent.better'), t('tool.rent.anyway')), facts };
      }
      case 'goal': {
        const r = goalSaving({ cost: v('t'), months: v('k'), saved: v('h'), inflation: v('i') });
        const left = Math.max(0, my.surplus);
        const over = r.monthly - left;
        return { title: t('tool.goal.need'), value: r.monthly, bad: my.ready && over > 0, note: !my.ready ? undefined : over > 0 ? t('tool.goal.over', { n: n(over) }) : t('tool.goal.fits'), facts: [[t('tool.goal.future'), n(r.futureCost)], ...(my.ready ? [[t('tool.goal.surplus'), n(left)] as [string, string]] : [])] };
      }
      case 'gam': {
        const turn = Math.min(Math.max(1, v('p')), v('k'));
        const r = gameyaOrSave({ payment: v('m'), months: v('k'), turn, returnPercent: v('r') });
        return { title: t(r.difference >= 0 ? 'tool.gam.wins' : 'tool.gam.aloneWins'), value: Math.abs(r.difference), note: t('tool.gam.get', { pot: n(r.pot), turn: n(turn) }), facts: [[t('tool.gam.end'), n(r.gameyaEnd)], [t('tool.gam.aloneEnd'), n(r.aloneEnd)]] };
      }
      case 'inf': {
        const r = inflationErosion({ amount: v('a'), inflation: v('i'), years: v('y') });
        return { title: t('tool.inf.worth'), value: r.worth, bad: true, note: t('tool.inf.today'), facts: [[t('tool.inf.lost'), n(r.lost)], [t('tool.inf.needed'), n(r.needed)]] };
      }
      case 'free': {
        const r = financialIndependence({ monthlySpending: v('m'), withdrawalRate: WITHDRAWAL, savings: my.savings });
        return { title: t('tool.free.need'), value: r.target, note: t('tool.free.have', { n: p(r.reachedPercent) }), facts: [[t('tool.free.yearly'), n(r.yearlySpending)], [t('tool.free.r'), p(WITHDRAWAL)], [t('tool.free.savings'), n(my.savings)]] };
      }
      case 'zak': {
        const gold21Price = my.assumptions?.gold21 ?? 0;
        if (!gold21Price) return { title: t('tool.zak.noGold'), value: 0, note: t('tool.zak.noGoldNote'), facts: [] };
        const r = zakat({ savings: v('a'), gold21Price, deduct: v('d') === 1 ? 'year' : v('d') === 2 ? 'all' : 'none', debtThisYear: my.debtYear, debtAll: my.debtAll });
        const facts: [string, string][] = [[t('tool.zak.nisab'), n(r.nisab)]];
        if (r.deducted) facts.push([t('tool.zak.deducted'), n(r.deducted)]);
        if (r.amountWithoutDeduction !== undefined) facts.push([t('tool.zak.without'), n(r.amountWithoutDeduction)]);
        if (r.amountDeductingAll !== undefined) facts.push([t('tool.zak.all'), n(r.amountDeductingAll)]);
        return r.isDue ? { title: t('tool.zak.due'), value: r.amount, note: t('tool.zak.dueNote'), facts } : { title: t('tool.zak.under'), value: r.shortOfNisab ?? 0, note: t('tool.zak.underNote'), facts };
      }
    }
  };
}
