import { abroadOrStay } from '@meezan/core/tools/abroadOrStay';
import { businessOrInvest } from '@meezan/core/tools/businessOrInvest';
import { carMonthlyCost } from '@meezan/core/tools/carMonthlyCost';
import { creditCardMinimum } from '@meezan/core/tools/creditCardMinimum';
import { educationCost } from '@meezan/core/tools/educationCost';
import { finishOrSell } from '@meezan/core/tools/finishOrSell';
import { foreignIncome } from '@meezan/core/tools/foreignIncome';
import { freelanceRunway } from '@meezan/core/tools/freelanceRunway';
import { goldOrCertificate } from '@meezan/core/tools/goldOrCertificate';
import { loanOrBreak } from '@meezan/core/tools/loanOrBreak';
import { netSalary } from '@meezan/core/tools/netSalary';
import { seasonalPlan } from '@meezan/core/tools/seasonalPlan';
import { treasuryBill } from '@meezan/core/tools/treasuryBill';
import { weddingBudget } from '@meezan/core/tools/weddingBudget';
import { cairoToday } from '@/lib/dates/cairoToday';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';
import type { ToolInputs } from './toolInputsStore';
import { useEvenAt } from './useEvenAt';
import type { MoreToolKey } from './toolList';
import type { ToolResult } from './toolResult';
import type { MyMoney } from '@/lib/queries/useMyMoney';

const WEDDING = ['f', 'g', 'h', 'e', 'o'] as const;

/** The answers of the tools added after the first eleven. */
export function useMoreResults(my: MyMoney): (tool: MoreToolKey, inputs: ToolInputs) => ToolResult {
  const { t, count } = useLocale();
  const evenAt = useEvenAt(my);
  const n = (v: number) => isolate(formatNumber(Math.round(v)));
  const p = (v: number) => isolate(formatPercent(v, { digits: 1 }));
  const time = (months: number) => (months >= 24 ? t('emergency.about', { time: count('year', Math.round(months / 12)) }) : count('month', months));
  return (tool, i) => {
    const v = (key: string) => i[key] ?? 0;
    const text = (key: string, params?: Record<string, string | number>) => t(`tool.${tool}.${key}` as TextKey, params);
    const against = (difference: number, first: string, second: string) => ({ title: text(difference >= 0 ? first : second), value: Math.abs(difference) });
    switch (tool) {
      case 'card': {
        const r = creditCardMinimum({ balance: v('a'), monthlyRate: v('r'), minimumPercent: v('l'), minimumAmount: v('f') });
        const first: [string, string] = [text('first'), n(r.firstPayment)];
        const fixed: [string, string][] = r.fixedMonths === null ? [] : [[text('fixed'), time(r.fixedMonths)]];
        if (r.months === null || r.interest === null) return { title: text('never'), answer: t('tool.buy.no'), note: text('neverNote'), bad: true, facts: [first, ...fixed] };
        return { title: text('interest'), value: r.interest, bad: r.interest > 0, note: text('after', { time: time(r.months) }), facts: [first, ...fixed, ...(r.fixedInterest === null ? [] : [[text('saved'), n(r.interest - r.fixedInterest)] as [string, string]])] };
      }
      case 'certloan': {
        const r = loanOrBreak({ need: v('a'), certificate: v('c'), refund: v('b'), certificateRate: v('r'), loanRate: v('w'), months: v('m') });
        if (r === null) return { title: text('covers'), answer: t('tool.buy.no'), note: text('coversNote', { n: n(v('b')) }), bad: true, facts: [] };
        return { ...against(r.difference, 'breakWins', 'loanWins'), facts: [[text('loan'), n(r.loanCost)], [text('break'), n(r.breakCost)], [text('broken'), n(r.broken)]] };
      }
      case 'finish': {
        const r = finishOrSell({ priceNow: v('p'), finishingCost: v('c'), priceFinished: v('t'), monthlyRent: v('m'), returnPercent: v('r'), years: v('y') });
        return { ...evenAt(r.growthNeeded, text('wins'), text('better'), text('anyway')), facts: [[text('sellEnd'), n(r.sellEnd)], [text('rents'), n(r.rentsEnd)]] };
      }
      case 'carcost': {
        const r = carMonthlyCost({ fuel: v('f'), upkeep: v('u'), yearlyFees: v('l') });
        const share: [string, string][] = my.income ? [[text('share'), p((r.monthly / my.income) * 100)]] : [];
        return { title: text('real'), value: r.monthly, plain: true, note: text('left'), facts: [...share, [text('fees'), n(r.feesMonthly)], [text('yearly'), n(r.yearly)]] };
      }
      case 'biz': {
        const r = businessOrInvest({ capital: v('a'), buyPrice: v('b'), sellPrice: v('c'), fixedCosts: v('f'), ownWage: v('w'), returnPercent: v('r') });
        if (r.salesToWin === null || r.salesToCover === null) return { title: text('noMargin'), answer: t('tool.buy.no'), note: text('noMarginNote'), bad: true, facts: [] };
        return { title: text('wins'), value: r.salesToWin, plain: true, note: text('daily', { n: n(r.salesToWin / 30) }), facts: [[text('cover'), n(r.salesToCover)], [text('invested'), n(r.invested)]] };
      }
      case 'runway': {
        const r = freelanceRunway({ savings: v('a'), monthlySpending: v('m'), lowIncome: v('i') });
        const none: [string, string][] = r.monthsWithoutIncome === null ? [] : [[text('none'), r.monthsWithoutIncome ? time(r.monthsWithoutIncome) : t('stress.lessMonth')]];
        if (r.months === null) return { title: text('safe'), answer: t('tool.buy.yes'), note: text('safeNote'), facts: none };
        return { title: text('last'), value: r.months, unit: t('decisions.unit.months'), bad: r.months < 3, facts: [...none, [text('gap'), n(r.gap)]] };
      }
      case 'salary': {
        const [r, other] = [netSalary({ gross: v('a'), on: cairoToday() }), netSalary({ gross: v('b'), on: cairoToday() })];
        return { title: text('net'), value: r.net, note: text('rules', { year: String(r.year) }), facts: [[text('insurance'), n(r.insurance)], [text('tax'), n(r.tax)], [text('fund'), n(r.fund)], ...(v('b') ? [[text('other'), n(other.net)], [text('diff'), n(Math.abs(other.net - r.net))]] as [string, string][] : [])] };
      }
      case 'abroad': {
        const r = abroadOrStay({ salaryAbroad: v('s'), livingAbroad: v('l'), exchangeRate: v('x'), homeWhileAway: v('f'), oneTimeCosts: v('c'), months: v('k'), salaryHome: v('h'), livingHome: v('e') });
        const back = !v('c') ? undefined : r.monthsToRecover === null ? text('noBack') : text('back', { time: time(r.monthsToRecover) });
        return { ...against(r.difference, 'goWins', 'stayWins'), note: back, facts: [[text('abroadEnd'), n(r.abroadEnd)], [text('homeEnd'), n(r.homeEnd)], [text('monthly'), n(r.monthlyAbroad)]] };
      }
      case 'goldcert': {
        const r = goldOrCertificate({ amount: v('a'), years: v('y'), certificateRate: v('r'), buyPrice: v('b'), sellPrice: v('c') });
        return { ...evenAt(r.growthNeeded, text('wins'), text('better'), text('anyway')), facts: [[text('certEnd'), n(r.certificateEnd)], [text('goldToday'), n(r.goldToday)]] };
      }
      case 'tbill': {
        const r = treasuryBill({ amount: v('a'), yieldPercent: v('r'), days: v('d') });
        return { title: text('net'), value: r.net, note: text('real', { n: p(r.netYield) }), facts: [[text('gain'), n(r.gain)], [text('tax'), n(r.tax)], [text('face'), n(r.face)], [text('discount'), p(r.discountRate)]] };
      }
      case 'fx': {
        const r = foreignIncome({ amount: v('a'), rateToday: v('x'), months: v('k'), poundReturn: v('r'), foreignReturn: v('w') });
        return { ...evenAt(r.riseNeeded, text('wins'), text('better'), text('anyway')), facts: [[text('today'), n(r.today)], [text('changeEnd'), n(r.changeEnd)], [text('keepEnd'), n(r.keepEnd)]] };
      }
      case 'wedding': {
        const r = weddingBudget({ costs: WEDDING.map(v), saved: v('s'), months: v('k') });
        const facts: [string, string][] = [[text('total'), n(r.total)], [text('left'), n(r.left)]];
        const biggest = r.biggest === null ? undefined : WEDDING[r.biggest];
        if (biggest) facts.push([text('biggest'), text(biggest)]);
        const over = r.monthly - Math.max(0, my.surplus);
        return { title: text(r.left ? 'need' : 'ready'), value: r.monthly, bad: my.ready && over > 0, note: !my.ready || !r.left ? undefined : over > 0 ? t('tool.goal.over', { n: n(over) }) : t('tool.goal.fits'), facts };
      }
      case 'edu': {
        const r = educationCost({ yearlyFees: v('a'), growthPercent: v('g'), yearsUntil: v('u'), yearsOfStudy: v('y') });
        return { title: text('need'), value: r.monthly, note: r.dueNow ? text('now', { n: n(r.dueNow) }) : undefined, facts: [[text('total'), n(r.total)], [text('first'), n(r.first)], [text('last'), n(r.last)]] };
      }
      case 'season': {
        const r = seasonalPlan({ seasons: [['a', 'b'], ['c', 'd'], ['e', 'f'], ['g', 'h']].map(([amount = '', left = '']) => ({ amount: v(amount), months: v(left) })) });
        if (r.nearest === null) return { title: text('nothing'), value: 0, note: text('nothingNote'), facts: [] };
        return { title: text('need'), value: r.monthly, note: r.monthlyAfter ? text('then', { n: n(r.monthlyAfter) }) : undefined, facts: [[text('total'), n(r.total)]] };
      }
    }
  };
}
