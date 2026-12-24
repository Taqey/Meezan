import { currencyMove } from '@meezan/core/planning/currencyMove';
import { jobLoss } from '@meezan/core/planning/jobLoss';
import { priceJump } from '@meezan/core/planning/priceJump';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { useMoney } from '@/lib/preferences/useMoney';
import type { MyMoney } from '@/lib/queries/useMyMoney';
import { useLocale } from '@/providers/useLocale';

export type Shock = 'job' | 'prices' | 'currency';

interface StressResult {
  title: string;
  answer: string;
  note?: string;
  bad: boolean;
  facts: [title: string, value: string][];
  /** One thing that would soften it. */
  advice: string;
}

export function useStress(my: MyMoney): (shock: Shock, percent: number) => StressResult {
  const { t, count } = useLocale();
  const money = useMoney();
  const p = (v: number) => isolate(formatPercent(v, { digits: 1 }));
  const time = (months: number) => (months > 24 ? t('emergency.about', { time: count('year', Math.round(months / 12)) }) : months ? count('month', months) : t('stress.lessMonth'));
  return (shock, percent) => {
    if (shock === 'job') {
      const r = jobLoss({ usable: my.usable, essentials: my.essentials, monthlyReserve: my.reserve, extras: my.extras });
      const short = r.months !== null && r.months < my.safeMonths;
      return {
        title: t('stress.job.title'), answer: r.months === null ? t('common.notAvailable') : time(r.months), bad: short,
        note: t('stress.job.target', { time: count('month', my.safeMonths) }),
        facts: [[t('stress.job.savings'), money(my.usable)], [t('stress.job.monthly'), money(r.monthly)], ...(r.usualMonths === null ? [] : [[t('stress.job.usual'), time(r.usualMonths)] as [string, string]])],
        advice: t(short ? 'stress.job.advice' : 'stress.job.fine'),
      };
    }
    if (shock === 'prices') {
      const r = priceJump({ income: my.income, essentials: my.essentials, extras: my.extras, monthlyReserve: my.reserve, cash: my.pounds, jumpPercent: percent });
      return {
        title: t(r.after < 0 ? 'stress.prices.short' : 'stress.prices.left'), answer: money(Math.abs(r.after)), bad: r.after < 0,
        note: t('stress.prices.if', { n: p(percent) }),
        facts: [[t('stress.prices.now'), money(r.before)], [t('stress.prices.more'), money(r.more)], [t('stress.prices.cash'), money(my.pounds)], [t('stress.prices.worth'), money(r.cashWorth)]],
        advice: t(r.after < 0 ? 'stress.prices.advice' : 'stress.prices.fine'),
      };
    }
    const r = currencyMove({ foreignSavings: my.foreign, poundSavings: my.pounds, movePercent: percent });
    const less = r.poundBuysPercent < 0;
    return {
      title: t(less ? 'stress.currency.less' : 'stress.currency.more'), answer: p(Math.abs(r.poundBuysPercent)), bad: less,
      note: t('stress.currency.if', { n: isolate(formatPercent(percent, { sign: true })) }),
      facts: [[t('stress.currency.pounds'), money(my.pounds)], [t('stress.currency.worth'), money(r.poundWorth)], ...(my.foreign ? [[t('stress.currency.foreign'), money(my.foreign)], [t(r.foreignChange < 0 ? 'stress.currency.falls' : 'stress.currency.grows'), money(Math.abs(r.foreignChange))]] as [string, string][] : [])],
      advice: t('stress.currency.advice'),
    };
  };
}
