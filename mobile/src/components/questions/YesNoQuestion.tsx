import { useLocale } from '@/providers/useLocale';
import { QuestionScreen } from '../wizard/QuestionScreen';
import type { QuestionProps } from './QuestionProps';

interface YesNoProps extends QuestionProps<boolean | undefined> {
  title: string;
  note: string;
  no?: string;
}

/** Two answers; tapping one moves on. */
export function YesNoQuestion({ title, note, no, value, onDone, onBack, middle }: YesNoProps) {
  const { t } = useLocale();
  return (
    <QuestionScreen
      question={{ key: title, kind: 'choice', title, note, options: [{ value: 'yes', title: t('common.yes') }, { value: 'no', title: no ?? t('common.no') }] }}
      value={value === undefined ? undefined : value ? 'yes' : 'no'} onAnswer={(answer) => onDone(answer === 'yes')} onBack={onBack} middle={middle}
    />
  );
}
