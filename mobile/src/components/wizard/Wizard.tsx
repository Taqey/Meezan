import { useEffect, useState } from 'react';
import type { ReactNode } from 'react';
import { BackHandler } from 'react-native';
import { useIsFocused } from 'expo-router';
import type { BtnPhase } from '../ui/Btn';
import { useLocale } from '@/providers/useLocale';
import { Dots } from '../ui/Dots';
import type { Answer, Question } from './Question';
import { QuestionScreen } from './QuestionScreen';

export type Answers = Record<string, Answer | undefined>;

interface WizardProps {
  /** The list can depend on what was answered so far. */
  questions(answers: Answers): readonly Question[];
  initial?: Answers;
  /** Changes one answer from a review page, then returns. */
  only?: string;
  /** Opens on a later question when the first ones are already known. */
  startAt?: number;
  /** Answers that open more questions keep going even when only one was asked for. */
  opens?(key: string, answers: Answers): boolean;
  /** Adjusts other answers after one changes. */
  settle?(answers: Answers, key: string): Answers;
  onDone(answers: Answers): void;
  onExit(): void;
  context?: string;
  end?: ReactNode;
  phase?: BtnPhase;
}

/** Walks through questions one screen at a time. Back always returns to the question before. */
export function Wizard({ questions, initial = {}, only, startAt = 0, opens, settle, onDone, onExit, context, end, phase }: WizardProps) {
  const { t } = useLocale();
  const [answers, setAnswers] = useState<Answers>(initial);
  const [at, setAt] = useState(() => Math.max(0, only ? questions(initial).findIndex((q) => q.key === only) : startAt));
  const [way, setWay] = useState<1 | -1>(1);
  const focused = useIsFocused();
  const list = questions(answers);
  const question = list[Math.min(at, list.length - 1)];
  const back = () => { if (only || at <= startAt) onExit(); else { setWay(-1); setAt(at - 1); } };
  useEffect(() => {
    if (!focused) return;
    const listener = BackHandler.addEventListener('hardwareBackPress', () => { back(); return true; });
    return () => listener.remove();
  });
  if (!question) return null;
  const answer = (value: Answer) => {
    const raw = { ...answers, [question.key]: value };
    const next = settle ? settle(raw, question.key) : raw;
    setAnswers(next);
    const after = questions(next);
    const here = after.findIndex((q) => q.key === question.key);
    if ((only && !opens?.(question.key, next)) || here + 1 >= after.length) onDone(next);
    else { setWay(1); setAt(here + 1); }
  };
  return (
    <QuestionScreen
      key={question.key} question={question} value={answers[question.key]} onAnswer={answer} onBack={back} way={way} context={context} end={end} phase={phase}
      submit={only ? t('common.save') : undefined} middle={only || list.length < 2 ? undefined : <Dots at={at + 1} of={list.length} />}
    />
  );
}
