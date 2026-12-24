import { useLocalSearchParams } from 'expo-router';
import { QuestionScreen } from '@/components/wizard/QuestionScreen';
import { useSetupFlow } from '@/lib/money/useSetupFlow';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';

export function SetupArrivedScreen() {
  const { t } = useLocale();
  const flow = useSetupFlow('payday');
  const { from, to } = useLocalSearchParams<{ from: string; to: string }>();
  return (
    <QuestionScreen
      question={{ key: 'arrived', kind: 'choice', title: t('setup.arrived.title'), note: t('setup.arrived.note'), options: [{ value: 'yes', title: t('setup.arrived.yes'), note: t('setup.arrived.yesNote') }, { value: 'no', title: t('setup.arrived.no'), note: t('setup.arrived.noNote') }] }}
      middle={flow.middle} end={flow.later} onBack={goBack} onAnswer={(value) => void flow.submit({ payday: { fromDay: Number(from), toDay: Number(to) }, salaryArrived: value === 'yes' })}
    />
  );
}
