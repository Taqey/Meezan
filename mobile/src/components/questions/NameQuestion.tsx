import { useRef, useState } from 'react';
import type { TextInputInstance } from 'react-native';
import { useLocale } from '@/providers/useLocale';
import { Btn } from '../ui/Btn';
import { Field } from '../ui/Field';
import { Header } from '../ui/Header';
import { Screen } from '../ui/Screen';
import { Title } from '../ui/Title';
import type { QuestionProps } from './QuestionProps';

const ok = (text: string) => text.trim().length > 1;

export function NameQuestion({ value, onDone, onBack, middle, submit, phase }: QuestionProps<{ firstName: string; lastName: string }>) {
  const { t } = useLocale();
  const [first, setFirst] = useState(value.firstName);
  const [last, setLast] = useState(value.lastName);
  const [checked, setChecked] = useState(false);
  const lastRef = useRef<TextInputInstance>(null);
  const send = () => {
    setChecked(true);
    if (ok(first) && ok(last)) onDone({ firstName: first.trim(), lastName: last.trim() });
  };
  return (
    <Screen header={<Header onBack={onBack} middle={middle} />} footer={<Btn testID="next" title={submit ?? t('common.continue')} phase={phase} onPress={send} />}>
      <Title title={t('name.title')} />
      <Field testID="first-name" label={t('name.first')} value={first} onChange={setFirst} good={ok(first)} error={checked && !ok(first) ? t('name.firstError') : undefined} autoComplete="given-name" returnKeyType="next" onSubmitEditing={() => lastRef.current?.focus()} />
      <Field testID="last-name" ref={lastRef} label={t('name.last')} value={last} onChange={setLast} good={ok(last)} error={checked && !ok(last) ? t('name.lastError') : undefined} autoComplete="family-name" returnKeyType="done" onSubmitEditing={send} />
    </Screen>
  );
}
