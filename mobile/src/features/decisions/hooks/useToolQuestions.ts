import type { RateKey } from '@meezan/core/contracts/assistant/RateKey';
import { monthsBetween } from '@meezan/core/money/dates/monthsBetween';
import { nextSeason } from '@meezan/core/money/dates/nextSeason';
import type { Question } from '@/components/wizard/Question';
import type { Answers } from '@/components/wizard/Wizard';
import { cairoToday } from '@/lib/dates/cairoToday';
import { monthIndex } from '@/lib/dates/monthIndex';
import { useDates } from '@/lib/dates/useDates';
import { usePriceTime } from '@/lib/dates/usePriceTime';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';
import { around } from '@/lib/format/around';
import { currencies, currencyOf } from './currencies';
import { toolAmounts } from './toolAmounts';
import { toolFields } from './toolFields';
import type { ToolField } from './toolField';
import type { ToolInputs } from './toolInputsStore';
import type { ToolKey } from './toolList';
import type { MyMoney } from '@/lib/queries/useMyMoney';

const BILL_DAYS = [91, 182, 273, 364];
/** A corrected month is kept as the month itself, so it never says "in two months" for ever. */
const pinOf = (f: ToolField) => `${f.key}@`;

/** The questions of a tool, where they start, and how each answer reads in the review. */
export function useToolQuestions(tool: ToolKey, my: MyMoney) {
  const { t, count } = useLocale();
  const dates = useDates();
  const when = usePriceTime();
  const { gold21, goldOn, goldAt, goldSource } = my.assumptions ?? {};
  const fields = toolFields[tool];
  /** Zakat stands on the price of gold, which is never asked. */
  const zakatNotes = tool !== 'zak' ? [] : [...(gold21 && goldOn ? [t('gold.zakatPrice', { n: gold21, time: when(goldOn, goldAt), source: isolate(goldSource ?? '') })] : []), ...(my.wornGold > 0 ? [t('gold.zakatWorn')] : []), t('gold.zakatAsk')];
  const rates = my.assumptions?.rates;
  const word = (f: ToolField, part = '') => t((f.kind === 'purpose' ? `purpose${part}` : f.kind === 'currency' ? `currency${part}` : `tool.${tool}.${f.key}${part}`) as TextKey);
  const purposes = ([1, 2, 3] as const).map((value) => ({ value, title: t(`purpose.${value}`), note: t(`purpose.${value}.note`) }));
  const coins = [...currencies, 'other' as const].map((key, i) => ({ value: i + 1, title: t(`currency.${key}`) }));
  const start = (f: ToolField): number => {
    if (f.mine === 'savings') return Math.round(my.savings);
    if (f.mine === 'reachable') return Math.round(my.reachable);
    if (f.mine === 'spending') return Math.round(my.spending);
    if (f.mine === 'income') return Math.round(my.income);
    if (f.mine === 'zakatable') return Math.round(my.zakatable);
    return f.start;
  };
  const keyOf = (f: ToolField, a: Answers): RateKey | undefined | null => (typeof f.from === 'function' ? f.from(a) : f.from);
  const rateOf = (f: ToolField, a: Answers) => {
    const key = keyOf(f, a);
    const rate = key && rates?.[key];
    return rate && { key, ...rate };
  };
  const needed = (f: ToolField, a: Answers) => !f.when || Number(a[f.when] ?? 0) > 0;
  const shown = (a: Answers) => fields.filter((f) => keyOf(f, a) !== null && !rateOf(f, a) && needed(f, a));
  const asked = (a: Answers) => shown(a).filter((f) => !f.season);
  const now = monthIndex(cairoToday());
  const fromCalendar = (f: ToolField) => (f.season ? Math.max(1, monthsBetween(cairoToday(), nextSeason(f.season, cairoToday()))) : f.start);

  /** An example of the same worth in the currency that was picked. */
  const inCurrency = (f: ToolField, a: Answers) => {
    const key = currencyOf(a);
    const [dollar, picked] = [rates?.usd?.value, key && rates?.[key]?.value];
    return dollar && picked ? Number(((f.start * dollar) / picked).toPrecision(2)) : f.start;
  };
  const note = (f: ToolField, a: Answers): string | undefined => {
    if (f.mine === 'zakatable') return [word(f, '.note'), my.wornGold > 0 ? t('gold.zakatWorn') : ''].filter(Boolean).join(' ');
    if (f.note || f.mine === 'savings') return word(f, '.note');
    if (f.season) return t('decisions.season');
    if (f.example) return t('decisions.exampleRate');
    if (f.kind === 'percent') return t('decisions.leaveIt');
    if (f.kind === 'foreign') return t('decisions.example', { n: inCurrency(f, a) });
    return f.kind === 'money' && !f.mine && f.start > 0 ? t('decisions.example', { n: f.start }) : undefined;
  };
  const debts = [0, 1, 2].map((value) => ({ value, title: t(`tool.zak.d.${value}` as TextKey), note: t(`tool.zak.d.${value}.note` as TextKey, { n: Math.round(value === 1 ? my.debtYear : my.debtAll) }) }));
  const question = (f: ToolField, answers: Answers): Question => {
    const base = { key: f.key, title: word(f, '.q'), note: note(f, answers) };
    switch (f.kind) {
      case 'money': return { ...base, kind: 'amount', zeroOk: f.start === 0, quick: toolAmounts(tool, f, answers, f.mine ? start(f) : 0) };
      case 'foreign': return { ...base, kind: 'amount', quick: around(inCurrency(f, answers)), unit: currencyOf(answers) ? coins[Number(answers.u) - 1]?.title : t('decisions.unit.foreign') };
      case 'currency': return { ...base, kind: 'choice', options: coins };
      case 'days': return { ...base, kind: 'choice', options: BILL_DAYS.map((value) => ({ value, title: count('day', value) })) };
      case 'purpose': return { ...base, kind: 'choice', options: purposes };
      case 'debts': return { ...base, kind: 'choice', note: t('tool.zak.d.note'), options: debts };
      case 'turn': return { ...base, kind: 'slider', min: 1, max: Math.max(2, Number(answers.k ?? 12)), step: 1, unit: t('decisions.unit.turn') };
      default: { const [min, max, step] = f.range ?? [0, 100, 1]; return { ...base, kind: 'slider', min, max, step, unit: f.kind === 'percent' ? '%' : f.kind === 'rate' ? t('common.pounds') : t(f.kind === 'months' ? 'decisions.unit.months' : 'decisions.unit.years') }; }
    }
  };
  const tapped = (f: ToolField) => ['debts', 'days', 'purpose', 'currency'].includes(f.kind);
  return {
    /** Lines of the review: what was asked, and the months worked out from the calendar. */
    fields: shown,
    /** Answers this tool still needs from what was saved, maybe by an older version of it. */
    missing: (saved: ToolInputs) => asked(saved).filter((f) => !(f.key in saved)),
    /** What goes on the phone: only what the person said, never a constant or a count of months. */
    keep: (a: Answers): ToolInputs => Object.fromEntries(shown(a).flatMap((f): [string, number][] => {
      const value = Number(a[f.key] ?? 0);
      if (!f.season) return [[f.key, value]];
      return a[f.key] === undefined || value === fromCalendar(f) ? [] : [[pinOf(f), now + value]];
    })),
    /** The saved answers with the constants and the calendar of today. */
    read: (saved: ToolInputs): ToolInputs => Object.fromEntries(fields.filter((f) => needed(f, saved)).map((f): [string, number] => {
      if (f.season) { const pinned = (saved[pinOf(f)] ?? 0) - now; return [f.key, pinned > 0 ? pinned : fromCalendar(f)]; }
      return [f.key, rateOf(f, saved)?.value ?? saved[f.key] ?? 0];
    })),
    /** The constants the result stands on, with their dates. */
    standsOn: (a: Answers) => [...fields.flatMap((f) => {
      const rate = rateOf(f, a);
      if (!rate) return [];
      const text = f.kind === 'rate' ? 'rate.currency' : rate.key.startsWith('bill') ? 'rate.bill' : `rate.${rate.key}`;
      return [t(text as TextKey, { rate: isolate(f.kind === 'rate' ? formatNumber(rate.value) : formatPercent(rate.value)), date: dates.full(rate.on) })];
    }), ...zakatNotes],
    questions: (answers: Answers): Question[] => asked(answers).map((f) => question(f, answers)),
    /** The same questions with the months, for changing one of them. */
    editable: (answers: Answers): Question[] => shown(answers).map((f) => question(f, answers)),
    /** Wheels start on a sensible value; example amounts start empty. */
    initial: (): Answers => Object.fromEntries(fields.filter((f) => !f.season).map((f) => [f.key, (f.kind === 'money' || f.kind === 'foreign') && !f.mine ? 0 : tapped(f) ? undefined : start(f)])),
    label: (f: ToolField) => word(f),
    text: (f: ToolField, inputs: ToolInputs): string => {
      const v = inputs[f.key] ?? 0;
      if (f.season) { const at = now + v; return `${count('month', v)}${t('common.comma')} ${dates.month(at % 12)}`; }
      if (f.kind === 'debts') return debts[v]?.title ?? '';
      if (f.kind === 'purpose') return purposes[v - 1]?.title ?? t('common.notWritten');
      if (f.kind === 'currency') return coins[v - 1]?.title ?? t('common.notWritten');
      if (f.kind === 'percent') return isolate(formatPercent(v));
      if (f.kind === 'days') return count('day', v);
      return f.kind === 'months' ? count('month', v) : f.kind === 'years' ? count('year', v) : isolate(formatNumber(v));
    },
  };
}
