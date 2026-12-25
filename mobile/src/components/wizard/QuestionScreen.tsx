import { useState } from 'react';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import { cairoToday } from '@/lib/dates/cairoToday';
import { monthIndex } from '@/lib/dates/monthIndex';
import type { BtnPhase } from '../ui/Btn';
import { useLocale } from '@/providers/useLocale';
import { AmountDisplay } from '../ui/AmountDisplay';
import { Btn } from '../ui/Btn';
import { Choice } from '../ui/Choice';
import { DayGrid } from '../ui/DayGrid';
import { Field } from '../ui/Field';
import { Header } from '../ui/Header';
import { LinkBtn } from '../ui/LinkBtn';
import { MonthGrid } from '../ui/MonthGrid';
import { NumberPad } from '../ui/NumberPad';
import { QuickAmounts } from '../ui/QuickAmounts';
import { Screen } from '../ui/Screen';
import { WheelField } from '../ui/WheelField';
import { Title } from '../ui/Title';
import { typeDigit } from '../ui/typeDigit';
import type { Answer, Question } from './Question';
import { WeightQuestion } from './WeightQuestion';

interface QuestionScreenProps {
  question: Question;
  value?: Answer;
  onAnswer(value: Answer): void;
  onBack(): void;
  context?: string;
  middle?: ReactNode;
  end?: ReactNode;
  submit?: string;
  phase?: BtnPhase;
  way?: 1 | -1;
}

/** One question, one screen. The kind of answer decides the input: pad, slider, month, day, choices or text. */
export function QuestionScreen({ question: q, value, onAnswer, onBack, context, middle, end, submit, phase, way }: QuestionScreenProps) {
  const { t } = useLocale();
  const [{ amount }, setTyped] = useState({ amount: typeof value === 'number' ? value : 0, fresh: true });
  const [picked, setPicked] = useState<Answer | undefined>(value);
  const [text, setText] = useState(typeof value === 'string' ? value : '');
  const next = submit ?? t('common.continue');
  const head = <Header onBack={onBack} middle={middle} end={end} />;
  const title = <Title title={q.title} note={q.note} context={context} />;
  const choose = (answer: Answer) => { setPicked(answer); setTimeout(() => onAnswer(answer), 260); };

  if (q.kind === 'amount') {
    const empty = !amount && !q.zeroOk;
    return (
      <Screen
        way={way} header={head} stretch
        footer={<>
          {q.quick ? <QuickAmounts amounts={q.quick} onPick={(v) => setTyped({ amount: v, fresh: true })} /> : null}
          <NumberPad extra={q.extra ?? '000'} onKey={(key) => setTyped((now) => ({ amount: typeDigit(now.amount, key, now.fresh), fresh: false }))} />
          <Btn testID="next" title={empty ? t('amount.type') : amount ? next : t('amount.zero')} disabled={empty} phase={phase} onPress={() => onAnswer(amount)} />
        </>}
      >
        {title}
        <AmountDisplay value={amount} unit={q.unit ?? t('common.pounds')} />
      </Screen>
    );
  }
  if (q.kind === 'weight') return <WeightQuestion value={typeof value === 'number' ? value : 0} unit={q.unit} quick={q.quick} submit={next} phase={phase} way={way} header={head} title={title} onAnswer={onAnswer} />;
  if (q.kind === 'slider') {
    const v = typeof picked === 'number' ? Math.max(q.min, picked) : q.min;
    return (
      <Screen way={way} header={head} footer={<Btn testID="next" title={next} phase={phase} onPress={() => onAnswer(v)} />}>
        {title}
        <WheelField value={v} onChange={setPicked} min={q.min} max={q.max} step={q.step} unit={q.unit} label={q.title} />
      </Screen>
    );
  }
  if (q.kind === 'month') {
    const v = typeof picked === 'number' && picked ? picked : monthIndex(cairoToday());
    return (
      <Screen way={way} header={head} footer={<Btn testID="next" title={next} phase={phase} onPress={() => onAnswer(v)} />}>
        {title}
        <MonthGrid value={v} onChange={setPicked} />
      </Screen>
    );
  }
  if (q.kind === 'day') {
    return (
      <Screen way={way} header={head} footer={<LinkBtn title={t('day.unknown')} onPress={() => onAnswer(0)} testID="day-unknown" />}>
        {title}
        <DayGrid label={q.title} isOn={(d) => d === picked} onPick={choose} />
      </Screen>
    );
  }
  if (q.kind === 'choice') {
    return (
      <Screen way={way} header={head}>
        {title}
        <View accessibilityRole="radiogroup" accessibilityLabel={q.title} style={{ gap: 12, marginTop: 22 }}>
          {q.options.map((o) => <Choice key={String(o.value)} on={picked === o.value} title={o.title} note={o.note} onPress={() => choose(o.value)} />)}
        </View>
      </Screen>
    );
  }
  const send = () => { if (text.trim()) onAnswer(text.trim()); };
  return (
    <Screen way={way} header={head} footer={<Btn testID="next" title={next} disabled={!text.trim()} phase={phase} onPress={send} />}>
      {title}
      <View style={{ marginTop: 10 }}><Field label={q.label} value={text} onChange={setText} onSubmitEditing={send} returnKeyType="done" testID="text" /></View>
    </Screen>
  );
}
