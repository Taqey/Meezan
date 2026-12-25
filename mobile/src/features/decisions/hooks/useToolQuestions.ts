import type { Question } from '@/components/wizard/Question';
import type { Answers } from '@/components/wizard/Wizard';
import { usePriceTime } from '@/lib/dates/usePriceTime';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';
import { around } from '@/lib/format/around';
import { toolAmounts } from './toolAmounts';
import { toolFields } from './toolFields';
import type { ToolField } from './toolField';
import type { ToolInputs } from './toolInputsStore';
import type { ToolKey } from './toolList';
import type { MyMoney } from '@/lib/queries/useMyMoney';

const BILL_DAYS = [91, 182, 273, 364];

/** The questions of a tool, where they start, and how each answer reads in the review. */
export function useToolQuestions(tool: ToolKey, my: MyMoney) {
  const { t, count } = useLocale();
  const when = usePriceTime();
  const { gold21, goldOn, goldAt, goldSource } = my.assumptions ?? {};
  const fields = toolFields[tool];
  const word = (f: ToolField, part = '') => t((f.kind === 'purpose' ? `purpose${part}` : `tool.${tool}.${f.key}${part}`) as TextKey);
  const purposes = ([1, 2, 3] as const).map((value) => ({ value, title: t(`purpose.${value}`), note: t(`purpose.${value}.note`) }));
  const start = (f: ToolField): number => {
    if (f.mine === 'savings') return Math.round(my.savings);
    if (f.mine === 'spending') return Math.round(my.spending);
    if (f.mine === 'income') return Math.round(my.income);
    if (f.mine === 'zakatable') return Math.round(my.zakatable);
    return f.from ? Math.round((my.assumptions?.[f.from] ?? f.start) * 2) / 2 : f.start;
  };
  const note = (f: ToolField): string | undefined => {
    if (f.mine === 'zakatable') return [word(f, '.note'), my.wornGold > 0 ? t('gold.zakatWorn') : ''].filter(Boolean).join(' ');
    if (f.mine === 'savings' || (tool === 'salary' && f.key === 'b')) return word(f, '.note');
    if (f.example) return t('decisions.exampleRate');
    if (f.kind === 'percent') return t('decisions.leaveIt');
    return (f.kind === 'money' || f.kind === 'foreign') && !f.mine && f.start > 0 ? t('decisions.example', { n: f.start }) : undefined;
  };
  const debts = [0, 1, 2].map((value) => ({ value, title: t(`tool.zak.d.${value}` as TextKey), note: t(`tool.zak.d.${value}.note` as TextKey, { n: Math.round(value === 1 ? my.debtYear : my.debtAll) }) }));
  const question = (f: ToolField, answers: Answers): Question => {
    const base = { key: f.key, title: word(f, '.q'), note: note(f) };
    switch (f.kind) {
      case 'money': return { ...base, kind: 'amount', zeroOk: f.start === 0, quick: toolAmounts(tool, f, answers, f.mine ? start(f) : 0) };
      case 'foreign': return { ...base, kind: 'amount', quick: around(f.start), unit: t('decisions.unit.foreign') };
      case 'days': return { ...base, kind: 'choice', options: BILL_DAYS.map((value) => ({ value, title: count('day', value) })) };
      case 'purpose': return { ...base, kind: 'choice', options: purposes };
      case 'debts': return { ...base, kind: 'choice', note: t('tool.zak.d.note'), options: debts };
      case 'turn': return { ...base, kind: 'slider', min: 1, max: Math.max(2, Number(answers.k ?? 12)), step: 1, unit: t('decisions.unit.turn') };
      default: { const [min, max, step] = f.range ?? [0, 100, 1]; return { ...base, kind: 'slider', min, max, step, unit: f.kind === 'percent' ? '%' : f.kind === 'rate' ? t('common.pounds') : t(f.kind === 'months' ? 'decisions.unit.months' : 'decisions.unit.years') }; }
    }
  };
  const asked = (answers: Answers) => fields.filter((f) => !f.from && (!f.when || Number(answers[f.when] ?? 0) > 0));
  const fixed = fields.filter((f) => f.from);
  return {
    fields: asked,
    /** The admin's numbers of today, laid over answers that were saved before. */
    constants: (): ToolInputs => Object.fromEntries(fixed.map((f) => [f.key, start(f)])),
    /** Which of them the result stands on. */
    standsOn: [
      ...fixed.map((f) => t(f.from === 'inflation' ? 'decisions.withInflation' : 'decisions.withReturn', { rate: isolate(formatPercent(start(f))) })),
      ...(tool !== 'zak' ? [] : [...(gold21 && goldOn ? [t('gold.zakatPrice', { n: gold21, time: when(goldOn, goldAt), source: isolate(goldSource ?? '') })] : []), ...(my.wornGold > 0 ? [t('gold.zakatWorn')] : []), t('gold.zakatAsk')]),
    ],
    questions: (answers: Answers): Question[] => asked(answers).map((f) => question(f, answers)),
    /** Sliders start on a sensible value; example amounts start empty. */
    initial: (): Answers => Object.fromEntries(fields.map((f) => [f.key, (f.kind === 'money' || f.kind === 'foreign') && !f.mine ? 0 : f.kind === 'debts' || f.kind === 'days' || f.kind === 'purpose' ? undefined : start(f)])),
    label: (f: ToolField) => word(f),
    text: (f: ToolField, inputs: ToolInputs): string => {
      const v = inputs[f.key] ?? 0;
      if (f.kind === 'debts') return debts[v]?.title ?? '';
      if (f.kind === 'purpose') return purposes[v - 1]?.title ?? t('common.notWritten');
      if (f.kind === 'percent') return isolate(formatPercent(v));
      if (f.kind === 'days') return count('day', v);
      return f.kind === 'months' ? count('month', v) : f.kind === 'years' ? count('year', v) : isolate(formatNumber(v));
    },
  };
}
