import type { Question } from '@/components/wizard/Question';
import type { Answers } from '@/components/wizard/Wizard';
import { useDates } from '@/lib/dates/useDates';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';
import { toolFields } from './toolFields';
import type { ToolField } from './toolFields';
import type { ToolInputs } from './toolInputsStore';
import type { ToolKey } from './toolList';
import type { MyMoney } from './useMyMoney';

const QUICK = [1000, 3000, 5000, 10000];
const QUICK_BIG = [5000, 20000, 50000, 100000];
const BIG = ['p', 'a', 't'];

/** The questions of a tool, where they start, and how each answer reads in the review. */
export function useToolQuestions(tool: ToolKey, my: MyMoney) {
  const { t, count } = useLocale();
  const dates = useDates();
  const fields = toolFields[tool];
  const word = (f: ToolField, part = '') => t(`tool.${tool}.${f.key}${part}` as TextKey);
  const start = (f: ToolField): number => {
    if (f.mine === 'savings') return Math.round(my.savings);
    if (f.mine === 'spending') return Math.round(my.spending);
    if (f.mine === 'gold') return my.assumptions?.gold21 ?? f.start;
    return f.from ? Math.round((my.assumptions?.[f.from] ?? f.start) * 2) / 2 : f.start;
  };
  const note = (f: ToolField): string | undefined => {
    if (f.mine === 'gold') return my.assumptions?.goldOn ? t('tool.zak.g.note', { date: dates.full(my.assumptions.goldOn), source: my.assumptions.goldSource ?? '' }) : undefined;
    if (f.mine === 'savings') return word(f, '.note');
    if (f.kind === 'percent') return t('decisions.leaveIt');
    return f.kind === 'money' && !f.mine && f.start > 0 ? t('decisions.example', { n: f.start }) : undefined;
  };
  const debts = [0, 1, 2].map((value) => ({ value, title: t(`tool.zak.d.${value}` as TextKey), note: t(`tool.zak.d.${value}.note` as TextKey, { n: Math.round(value === 1 ? my.debtYear : my.debtAll) }) }));
  const question = (f: ToolField, answers: Answers): Question => {
    const base = { key: f.key, title: word(f, '.q'), note: note(f) };
    switch (f.kind) {
      case 'money': return { ...base, kind: 'amount', zeroOk: f.start === 0, quick: f.mine === 'gold' ? undefined : BIG.includes(f.key) ? QUICK_BIG : QUICK };
      case 'debts': return { ...base, kind: 'choice', note: t('tool.zak.d.note'), options: debts };
      case 'turn': return { ...base, kind: 'slider', min: 1, max: Math.max(2, Number(answers.k ?? 12)), step: 1, unit: t('decisions.unit.turn') };
      default: { const [min, max, step] = f.range ?? [0, 100, 1]; return { ...base, kind: 'slider', min, max, step, unit: f.kind === 'percent' ? '%' : t(f.kind === 'months' ? 'decisions.unit.months' : 'decisions.unit.years') }; }
    }
  };
  return {
    fields,
    questions: (answers: Answers): Question[] => fields.map((f) => question(f, answers)),
    /** Sliders start on a sensible value; example amounts start empty. */
    initial: (): Answers => Object.fromEntries(fields.map((f) => [f.key, f.kind === 'money' && !f.mine ? 0 : f.kind === 'debts' ? undefined : start(f)])),
    label: (f: ToolField) => word(f),
    text: (f: ToolField, inputs: ToolInputs): string => {
      const v = inputs[f.key] ?? 0;
      if (f.kind === 'debts') return debts[v]?.title ?? '';
      if (f.kind === 'percent') return isolate(formatPercent(v));
      return f.kind === 'months' ? count('month', v) : f.kind === 'years' ? count('year', v) : isolate(formatNumber(v));
    },
  };
}
