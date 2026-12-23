import type { AssessmentDto } from '@meezan/core/contracts/assistant/AssessmentDto';
import { useQueryClient } from '@tanstack/react-query';
import { router, useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { Dots } from '@/components/ui/Dots';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { ListBones } from '@/components/ui/ListBones';
import { Screen } from '@/components/ui/Screen';
import { Trouble } from '@/components/ui/Trouble';
import { QuestionScreen } from '@/components/wizard/QuestionScreen';
import { useErrorText } from '@/lib/errors/useErrorText';
import type { TextKey } from '@/lib/i18n/types';
import { useBackButton } from '@/lib/motion/useBackButton';
import { goBack } from '@/lib/nav/goBack';
import { keys } from '@/lib/queries/keys';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { assistantApi } from '../api/assistantApi';
import { investQuestions, partStarts } from '../hooks/investQuestions';
import { useAssessment } from '../hooks/useAssistantData';

/** Every answer is saved at once, so the user can stop anywhere and come back to the same question. */
export function InvestQuestionsScreen() {
  const { again } = useLocalSearchParams<{ again?: string }>();
  const query = useAssessment();
  if (query.data) return <Questions known={query.data.answers} again={again === '1'} />;
  return <Screen header={<Header onBack={goBack} />}>{query.isError ? <Trouble error={query.error} retry={() => void query.refetch()} /> : <ListBones title rows={4} rowHeight={86} />}</Screen>;
}

function Questions({ known, again }: { known: AssessmentDto['answers']; again: boolean }) {
  const { t } = useLocale();
  const client = useQueryClient();
  const refresh = useRefreshMoney();
  const errorText = useErrorText();
  const [answers, setAnswers] = useState(known);
  const [at, setAt] = useState(() => (again ? 0 : Math.max(0, investQuestions.findIndex((q) => known[q.key] === undefined))));
  const [way, setWay] = useState<1 | -1>(1);
  const back = () => { if (at === 0) goBack(); else { setWay(-1); setAt(at - 1); } };
  useBackButton(back);
  const q = investQuestions[at] ?? investQuestions[0];
  const failed = (error: unknown) => toast(errorText(error));
  const answer = (value: string | number) => {
    const next = { ...answers, [q.key]: value };
    setAnswers(next);
    if (at < investQuestions.length - 1) {
      setWay(1);
      setAt(at + 1);
      void assistantApi.answer({ [q.key]: value }).then((data) => client.setQueryData(keys.assessment, data), failed);
      return;
    }
    // The last one sends everything, in case an earlier save did not arrive.
    void assistantApi.answer(next).then(() => { refresh(); router.replace('/invest'); }, failed);
  };
  return (
    <QuestionScreen
      key={q.key} way={way} question={{ key: q.key, kind: 'choice', title: t(`invest.q.${q.key}`), options: q.values.map((value) => ({ value, title: t(`invest.q.${q.key}.${value}` as TextKey) })) }} value={answers[q.key]} context={t(`invest.part.${q.part}`)}
      onAnswer={answer} onBack={back} middle={<Dots at={at + 1} of={investQuestions.length} breaks={partStarts} />} end={<LinkBtn testID="later" title={t('common.later')} onPress={() => { refresh(); goBack(); }} />}
    />
  );
}
