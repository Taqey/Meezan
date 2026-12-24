import type { AlertRule } from '@meezan/core/contracts/account/AlertRule';
import type { FavouriteKind } from '@meezan/core/contracts/account/FavouriteKind';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { useLocalSearchParams } from 'expo-router';
import { Header } from '@/components/ui/Header';
import { Load } from '@/components/ui/Load';
import { Screen } from '@/components/ui/Screen';
import type { Question } from '@/components/wizard/Question';
import { Wizard } from '@/components/wizard/Wizard';
import type { Answers } from '@/components/wizard/Wizard';
import { useErrorText } from '@/lib/errors/useErrorText';
import { formatNumber } from '@/lib/format/formatNumber';
import { isolate } from '@/lib/i18n/isolate';
import { useBusy } from '@/lib/motion/useBusy';
import { goBack } from '@/lib/nav/goBack';
import { keys } from '@/lib/queries/keys';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { watchApi } from '../api/watchApi';
import { alertPriceRange, roundPrice } from '../hooks/alertPriceRange';

interface Subject {
  name: string;
  price?: number;
  hasFair: boolean;
}

const readSubject = async (kind: FavouriteKind, code: string, signal: AbortSignal): Promise<Subject> => {
  if (kind === 'fund') return { ...(await watchApi.fund(code, signal)), hasFair: false };
  const stock = await watchApi.stock(code, signal);
  return { ...stock, hasFair: stock.fair.length > 0 };
};

/** What to watch for, then the price if it is about a price. */
export function NewAlertScreen() {
  const params = useLocalSearchParams<{ kind: FavouriteKind; code: string }>();
  const kind: FavouriteKind = params.kind === 'fund' ? 'fund' : 'stock';
  const { lang } = useLocale();
  const subject = useQuery({ queryKey: [...keys.market, 'watched', kind, params.code, lang], queryFn: ({ signal }) => readSubject(kind, params.code, signal) });
  if (!subject.data) return <Screen header={<Header onBack={goBack} />}><Load query={subject}>{() => null}</Load></Screen>;
  return <Ask kind={kind} code={params.code} subject={subject.data} />;
}

function Ask({ kind, code, subject: { name, price, hasFair } }: { kind: FavouriteKind; code: string; subject: Subject }) {
  const { t } = useLocale();
  const client = useQueryClient();
  const errorText = useErrorText();
  const { phase, run } = useBusy();
  const rules: AlertRule[] = [...(price ? (['priceAbove', 'priceBelow'] as const) : []), ...(kind === 'stock' ? [...(hasFair ? (['belowFairValue'] as const) : []), 'shariahChanged' as const] : [])];
  const needsPrice = (rule: unknown) => rule === 'priceAbove' || rule === 'priceBelow';
  const questions = ({ rule }: Answers): Question[] => {
    const first: Question = { key: 'rule', kind: 'choice', title: t('alerts.new'), options: rules.map((value) => ({ value, title: t(`alerts.${value}`), note: value === 'belowFairValue' ? t('alerts.belowFairValue.note') : undefined })) };
    if (!price || (rule !== 'priceAbove' && rule !== 'priceBelow')) return [first];
    const { min, max, step } = alertPriceRange(price, rule);
    return [first, { key: 'price', kind: 'slider', title: t(rule === 'priceAbove' ? 'alerts.askAbove' : 'alerts.askBelow'), note: t('alerts.now', { price: isolate(formatNumber(price)) }), min, max, step, unit: t(kind === 'stock' ? 'common.pounds' : 'alerts.unit') }];
  };
  const settle = (answers: Answers, key: string): Answers => (key === 'rule' && price && (answers.rule === 'priceAbove' || answers.rule === 'priceBelow') ? { ...answers, price: alertPriceRange(price, answers.rule).start } : answers);
  const done = ({ rule, price: at }: Answers) => void run(
    () => watchApi.add({ kind, code, rule: rule as AlertRule, threshold: needsPrice(rule) ? roundPrice(Number(at)) : undefined }),
    () => { void client.invalidateQueries({ queryKey: keys.alerts }); goBack(); toast(t('alerts.saved')); },
    (error) => toast(errorText(error)),
  );
  return <Wizard context={name} questions={questions} settle={settle} phase={phase} onExit={goBack} onDone={done} />;
}
