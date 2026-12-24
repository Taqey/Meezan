import { router } from 'expo-router';
import { QuestionScreen } from '@/components/wizard/QuestionScreen';
import { useSetupFlow } from '@/lib/money/useSetupFlow';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';

export function SetupCommitmentsScreen() {
  const { t } = useLocale();
  const flow = useSetupFlow('commitments');
  return (
    <QuestionScreen
      question={{ key: 'commitments', kind: 'choice', title: t('setup.commitments.title'), note: t('setup.commitments.note'), options: [{ value: 'yes', title: t('common.yes') }, { value: 'no', title: t('common.no') }] }}
      middle={flow.middle} end={flow.later} onBack={goBack} onAnswer={(value) => { if (value === 'yes') router.push('/commitments/new'); else void flow.submit({ noCommitments: true }); }}
    />
  );
}
