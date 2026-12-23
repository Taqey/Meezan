import type { CommitmentBody } from '@meezan/core/contracts/money/CommitmentBody';
import type { CommitmentType } from '@meezan/core/contracts/money/CommitmentType';
import type { ReactNode } from 'react';
import { useState } from 'react';
import { Btn } from '@/components/ui/Btn';
import type { BtnPhase } from '@/components/ui/Btn';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { Wizard } from '@/components/wizard/Wizard';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useLocale } from '@/providers/useLocale';
import { bodyOf } from '../hooks/commitmentDraft';
import type { CommitmentDraft } from '../hooks/commitmentDraft';
import { checkCommitment } from '../hooks/checkCommitment';
import { settleCommitment } from '../hooks/settleCommitment';
import { useAnswerText } from '../hooks/useAnswerText';
import { useCommitmentQuestions } from '../hooks/useCommitmentQuestions';
import { CommitmentPreview } from './CommitmentPreview';

interface CommitmentReviewProps {
  type: CommitmentType;
  draft: CommitmentDraft;
  onChange(draft: CommitmentDraft): void;
  onSave(body: CommitmentBody): void;
  onBack(): void;
  saveTitle: string;
  phase: BtnPhase;
  end?: ReactNode;
}

/** The result and every answer in a row; tapping one changes only that answer. */
export function CommitmentReview({ type, draft, onChange, onSave, onBack, saveTitle, phase, end }: CommitmentReviewProps) {
  const { t } = useLocale();
  const questions = useCommitmentQuestions(type);
  const text = useAnswerText(type);
  const [editing, setEditing] = useState<string | null>(null);
  const [error, setError] = useState('');
  const body = bodyOf(type, draft);
  if (editing) {
    return <Wizard questions={questions} initial={draft} only={editing} opens={(key, a) => key === 'interest' ? a.interest !== 'no' : key === 'cash' && a.interest === 'calc'} settle={(a, key) => settleCommitment(a, key, true)} context={t(`commitment.${type}`)} onExit={() => setEditing(null)} onDone={(a) => { onChange(a); setError(''); setEditing(null); }} />;
  }
  const save = () => { const problem = checkCommitment(body, cairoToday()); if (problem) setError(t(problem)); else onSave(body); };
  return (
    <Screen way={-1} header={<Header onBack={onBack} end={end} />} footer={<Btn testID="save" title={saveTitle} phase={phase} onPress={save} />}>
      <Title title={t(`commitment.${type}`)} />
      <CommitmentPreview body={body} />
      {error ? <Txt accessibilityRole="alert" size={15.5} weight="semibold" color="negative" style={{ marginTop: 8 }}>{error}</Txt> : null}
      <Heading title={t('savings.tapToEdit')} />
      <Group>{questions(draft).map((q) => <Row key={q.key} testID={`answer-${q.key}`} title={text.label(q.key)} value={text.value(q, draft[q.key])} onPress={() => setEditing(q.key)} />)}</Group>
    </Screen>
  );
}
